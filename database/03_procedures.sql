/*
    Запускати після 01_schema.sql. Використовується CREATE OR ALTER,
    тому скрипт можна запускати повторно — він оновить наявні процедури.
*/

USE Library;
GO

/* ========================= Процедури, які викликає застосунок ========================= */

/*
    issueBook: видача книги читачу.

    Раніше процедура напряму зменшувала Books.available_count і повідомляла
    про помилки через PRINT (клієнтський застосунок не отримує їх як помилку).

    Тепер:
      * процедура перевіряє вхідні дані та додає рядок у Lendings;
      * зменшенням available_count займається тригер tr_Lendings_Stock
        (один механізм керування запасом замість двох);
      * помилки генеруються як користувацькі виключення THROW 50001,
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

    -- Перевірки параметрів (до відкриття транзакції)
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

    BEGIN TRY
        BEGIN TRANSACTION;

        -- UPDLOCK: щоб дві одночасні видачі не прочитали той самий залишок
        SELECT @current_available = available_count,
               @title = title
        FROM dbo.Books WITH (UPDLOCK, ROWLOCK)
        WHERE book_id = @book_id;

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

        -- available_count зменшить тригер tr_Lendings_Stock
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

/*
    insertGenre: додавання нового жанру.

    Додано перевірку назви: дозволено лише українські літери, пробіл, дефіс
    та апостроф, і назва має містити хоча б одну українську літеру.
    Collation бази Ukrainian_CI_AS нечутлива до регістру, тому великі літери
    також проходять перевірку.

    Порушення генерує користувацьке виключення THROW 50003,
    яке клієнт отримує як SqlException з Number = 50003.
*/
CREATE OR ALTER PROCEDURE dbo.insertGenre
    @new_name nvarchar(50)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @name nvarchar(50) = TRIM(@new_name);
    DECLARE @i int = 1;
    DECLARE @ch nvarchar(1);
    DECLARE @has_letter bit = 0;
    DECLARE @msg nvarchar(400);

    IF @name IS NULL OR @name = N''
    BEGIN
        THROW 50003, N'Помилка: назва жанру не може бути порожньою.', 1;
    END;

    WHILE @i <= LEN(@name)
    BEGIN
        SET @ch = SUBSTRING(@name, @i, 1);

        IF @ch IN (N'а', N'б', N'в', N'г', N'ґ', N'д', N'е', N'є', N'ж', N'з', N'и',
                   N'і', N'ї', N'й', N'к', N'л', N'м', N'н', N'о', N'п', N'р', N'с',
                   N'т', N'у', N'ф', N'х', N'ц', N'ч', N'ш', N'щ', N'ь', N'ю', N'я')
        BEGIN
            SET @has_letter = 1;
        END
        ELSE IF @ch NOT IN (N' ', N'-', N'''')
        BEGIN
            SET @msg =
                N'Помилка: назва жанру містить недопустимий символ. Дозволено лише українські літери, пробіл, дефіс та апостроф.';
            THROW 50003, @msg, 1;
        END;

        SET @i += 1;
    END;

    IF @has_letter = 0
    BEGIN
        THROW 50003, N'Помилка: назва жанру має містити хоча б одну українську літеру.', 1;
    END;

    INSERT INTO dbo.Genres (name)
    VALUES (@name);
END;
GO

CREATE OR ALTER PROCEDURE setDescription @genre_name nvarchar(50)
AS
BEGIN
    DECLARE @min_cnt float, @max_cnt float, @range float, @low_boundary float, @high_boundary float;

    SELECT @min_cnt = MIN(b.available_count),
    @max_cnt = MAX(b.available_count)
    FROM Books b
    JOIN Books_Genres bg ON b.book_id = bg.book_id
    JOIN Genres g ON bg.genre_id = g.genre_id
    WHERE g.name = @genre_name;
    SET @range = @max_cnt - @min_cnt;
    SET @low_boundary = (@range * 0.1) + @min_cnt;
    SET @high_boundary = @max_cnt - (@range * 0.1);
    UPDATE b
    SET b.description =
        CASE
            WHEN b.available_count <= @low_boundary THEN N'Мало книг залишилося'
            WHEN b.available_count >= @high_boundary THEN N'Багато книг залишилося'
            ELSE b.description
        END
    FROM Books b
    JOIN Books_Genres bg ON b.book_id = bg.book_id
    JOIN Genres g ON bg.genre_id = g.genre_id
    WHERE g.name = @genre_name AND @range > 0;
END;
GO


/* ========================= Інші процедури з попередніх лабораторних робіт ========================= */

CREATE OR ALTER PROCEDURE set_desc
    @genre_name NVARCHAR(50)
AS
BEGIN
    DECLARE @min_cnt FLOAT, @max_cnt FLOAT, @range FLOAT, @low_boundary FLOAT, @high_boundary FLOAT;
    SELECT
        @min_cnt = MIN(b.available_count),
        @max_cnt = MAX(b.available_count)
    FROM Books b
    JOIN Books_Genres bg ON b.book_id = bg.book_id
    JOIN Genres g ON bg.genre_id = g.genre_id
    WHERE g.name = @genre_name;
    SET @range = @max_cnt - @min_cnt;
    SET @low_boundary = (@range * 0.1) + @min_cnt;
    SET @high_boundary = @max_cnt - (@range * 0.1);
    UPDATE b
    SET b.description =
    CASE
        WHEN b.available_count <= @low_boundary THEN N'Мало книг залишилося'
        WHEN b.available_count >= @high_boundary THEN N'Багато книг залишилося'
        ELSE b.description
    END
    FROM Books b
    JOIN Books_Genres bg ON b.book_id = bg.book_id
    JOIN Genres g ON bg.genre_id = g.genre_id
    WHERE g.name = @genre_name AND @range > 0;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GetGenreBooksCursor
    @genre_name nvarchar(50),
    @books_cursor CURSOR VARYING OUTPUT
AS
BEGIN
    SET @books_cursor = CURSOR LOCAL SCROLL STATIC FOR
        SELECT b.title, b.available_count
        FROM Books b
        JOIN Books_Genres bg ON bg.book_id = b.book_id
        JOIN Genres g ON g.genre_id = bg.genre_id
        WHERE g.name = @genre_name
        ORDER BY b.title;
    OPEN @books_cursor;
END
GO
