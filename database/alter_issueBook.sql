USE Library;
GO

/*
    issueBook: видача книги читачу.

    Раніше процедура напряму зменшувала Books.available_count і повідомляла
    про помилки через PRINT.

    Тепер:
      * процедура лише перевіряє вхідні дані та додає рядок у Lendings;
      * зменшенням available_count займається тригер tr_Lendings_Stock
        (один механізм керування запасом замість двох);
      * усі помилки генеруються як користувацькі виключення THROW 50001,
        які клієнт отримує як SqlException з Number = 50001.

    Повертає ідентифікатор створеної видачі (lending_id).
*/
CREATE OR ALTER PROCEDURE dbo.issueBook
    @book_id   int,
    @reader_id int,
    @quantity  int = 1,
    @days      int = 14,     -- строк видачі в днях
    @ticket_no int = NULL    -- номер квитка; якщо не задано, генерується автоматично
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @msg nvarchar(400);
    DECLARE @current_available int;
    DECLARE @title nvarchar(200);
    DECLARE @new_id int;

    IF @quantity IS NULL OR @quantity <= 0
    BEGIN
        SET @msg = CONCAT(N'Помилка: кількість примірників має бути більшою за 0 (передано: ',
                          ISNULL(CAST(@quantity AS nvarchar(20)), N'NULL'), N').');
        THROW 50001, @msg, 1;
    END;

    IF @days IS NULL OR @days <= 0
    BEGIN
        SET @msg = CONCAT(N'Помилка: строк видачі має бути більшим за 0 днів (передано: ',
                          ISNULL(CAST(@days AS nvarchar(20)), N'NULL'), N').');
        THROW 50001, @msg, 1;
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.Readers WHERE reader_id = @reader_id)
    BEGIN
        SET @msg = CONCAT(N'Помилка: читача з ідентифікатором #', @reader_id, N' не існує.');
        THROW 50001, @msg, 1;
    END;

    BEGIN TRY
        BEGIN TRANSACTION;

        SELECT @current_available = available_count,
               @title = title
        FROM dbo.Books WITH (UPDLOCK, ROWLOCK)
        WHERE book_id = @book_id;

        IF @current_available IS NULL
        BEGIN
            SET @msg = CONCAT(N'Помилка: книги з ідентифікатором #', @book_id, N' не існує.');
            THROW 50001, @msg, 1;
        END;

        IF @current_available < @quantity
        BEGIN
            SET @msg = CONCAT(N'Помилка: недостатньо примірників книги "', @title,
                              N'" для видачі. Запитано: ', @quantity,
                              N', в наявності лише: ', @current_available, N'.');
            THROW 50001, @msg, 1;
        END;

        IF @ticket_no IS NULL
            SELECT @ticket_no = ISNULL(MAX(ticket_no), 10000) + 1
            FROM dbo.Lendings WITH (UPDLOCK);

        INSERT INTO dbo.Lendings (ticket_no, book_id, reader_id, quantity, lending_date, due_date, return_date)
        VALUES (@ticket_no, @book_id, @reader_id, @quantity,
                CAST(GETDATE() AS date), DATEADD(day, @days, CAST(GETDATE() AS date)), NULL);

        SET @new_id = SCOPE_IDENTITY();

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;  -- прокидаємо виключення далі клієнту
    END CATCH;

    SELECT @new_id AS lending_id;
END;
GO

/* Приклади виклику
EXEC dbo.issueBook @book_id = 2,   @reader_id = 1,   @quantity = 1;    -- успішна видача
EXEC dbo.issueBook @book_id = 999, @reader_id = 1,   @quantity = 1;    -- 50001: книги не існує
EXEC dbo.issueBook @book_id = 2,   @reader_id = 999, @quantity = 1;    -- 50001: читача не існує
EXEC dbo.issueBook @book_id = 3,   @reader_id = 1,   @quantity = 100;  -- 50001: недостатньо примірників
EXEC dbo.issueBook @book_id = 2,   @reader_id = 1,   @quantity = 0;    -- 50001: некоректна кількість
*/
