/*
    Запускати після 01_schema.sql. Використовується CREATE OR ALTER,
    тому скрипт можна запускати повторно — він оновить наявні функції.
*/

USE Library;
GO

/* ========================= Скалярні функції ========================= */

CREATE OR ALTER FUNCTION countBooksBeforeYear( @target_year int )
RETURNS int
AS
BEGIN
    DECLARE @temp_count int;
    SET @temp_count = (
        SELECT COUNT(*)
        FROM Books
        WHERE year < @target_year
    );
    RETURN @temp_count;
END;
GO

/*
    cntOfAuthors: кількість авторів жанру, які мають книги, видані після заданого року.

    Виправлення: функція була оголошена як RETURNS nvarchar(5), тому рядок
    'Інформація відсутня' обрізався до 'Інфор'. Тип результату збільшено
    до nvarchar(50) (як у змінної @result). Логіка функції не змінилася.
*/
CREATE OR ALTER FUNCTION dbo.cntOfAuthors(@year_of_publishing int, @book_genre nvarchar(50))
RETURNS nvarchar(50)
AS
BEGIN
    DECLARE @count_of_authors int, @result nvarchar(50);

    SELECT @count_of_authors = COUNT(DISTINCT a.author_id)
    FROM Authors a
    JOIN Books_Authors ba ON a.author_id = ba.author_id
    JOIN Books b ON b.book_id = ba.book_id
    JOIN Books_Genres bg ON bg.book_id = b.book_id
    JOIN Genres g ON g.genre_id = bg.genre_id
    WHERE b.year > @year_of_publishing AND g.name = @book_genre;

    IF (@count_of_authors = 0) SET @result = N'Інформація відсутня';
    ELSE SET @result = CAST(@count_of_authors AS nvarchar(50));

    RETURN @result;
END;
GO

CREATE OR ALTER FUNCTION lessThanAvgAvailable()
RETURNS int
AS
BEGIN
    DECLARE @row_count int;
    SET @row_count = (
        SELECT COUNT(*) FROM Books
        WHERE available_count < (SELECT AVG(CAST(available_count AS float)) FROM Books)
    );
    RETURN @row_count;
END;
GO


/* ========================= Табличні функції ========================= */

--Авторів у кого найбільша кількість книжок
CREATE OR ALTER FUNCTION authorsWithMostBooks()
RETURNS TABLE
AS
RETURN
(
	SELECT a.name, a.surname, COUNT(book_id) AS total_books
	FROM Authors a
	JOIN Books_Authors ba ON a.author_id = ba.author_id
	GROUP BY a.author_id, a.name, a.surname
	HAVING COUNT(ba.author_id) =
	(SELECT MAX(book_count) FROM
	(SELECT COUNT(book_id) AS book_count FROM Books_Authors
	GROUP BY author_id) AS subQuery
	)
);
GO

CREATE OR ALTER FUNCTION fn_LendingsOfEveryIthBook (@genre_name nvarchar(50), @i int)
RETURNS @returntable TABLE
(
    book_no int,
    title nvarchar(100),
    reader nvarchar(100),
    ticket_no int,
    quantity int,
    lending_date date,
    return_date date
)
AS
BEGIN
    IF @i IS NULL OR @i < 1 RETURN;

    DECLARE @idx int = @i;
    DECLARE @the_book_id int, @the_title nvarchar(100);

    DECLARE genre_books_cursor CURSOR
    SCROLL STATIC READ_ONLY LOCAL FOR
        SELECT b.book_id, b.title
        FROM Books b
        INNER JOIN Books_Genres bg ON bg.book_id = b.book_id
        INNER JOIN Genres g ON g.genre_id = bg.genre_id
        WHERE g.name = @genre_name
          AND EXISTS (SELECT 1 FROM Lendings l WHERE l.book_id = b.book_id)
        ORDER BY b.book_id;

    OPEN genre_books_cursor;

    FETCH ABSOLUTE @idx FROM genre_books_cursor INTO @the_book_id, @the_title;

    WHILE @@FETCH_STATUS = 0
    BEGIN
        INSERT INTO @returntable
        SELECT @idx, @the_title, r.full_name, l.ticket_no, l.quantity,
               l.lending_date, l.return_date
        FROM Lendings l
        INNER JOIN Readers r ON r.reader_id = l.reader_id
        WHERE l.book_id = @the_book_id;

        SET @idx = @idx + @i;
        FETCH ABSOLUTE @idx FROM genre_books_cursor INTO @the_book_id, @the_title;
    END

    CLOSE genre_books_cursor;
    DEALLOCATE genre_books_cursor;
    RETURN;
END
GO

CREATE OR ALTER FUNCTION fn_EverySecondLentBook (@min_quantity int)
RETURNS @returntable TABLE
(
    title nvarchar(100),
    lent_quantity int,
    year int,
    available_count int
)
AS
BEGIN
    DECLARE @idx int = 1;
    DECLARE @idx_delta int = 2;

    DECLARE @the_title nvarchar(100),
            @the_lent_quantity int,
            @the_year int,
            @the_available_count int;

    DECLARE books_cursor CURSOR
    SCROLL DYNAMIC READ_ONLY LOCAL FOR
        SELECT b.title, SUM(l.quantity) AS lent_qua, b.year, b.available_count
        FROM Books b
        INNER JOIN Lendings l
            ON b.book_id = l.book_id
        GROUP BY b.book_id, b.title, b.year, b.available_count
        HAVING SUM(l.quantity) > @min_quantity
        ORDER BY b.book_id;

    OPEN books_cursor;

    FETCH ABSOLUTE @idx FROM books_cursor
        INTO @the_title, @the_lent_quantity, @the_year, @the_available_count;

    WHILE @@FETCH_STATUS = 0
    BEGIN
        INSERT INTO @returntable
            VALUES (@the_title, @the_lent_quantity, @the_year, @the_available_count);

        SET @idx = @idx + @idx_delta;
        FETCH ABSOLUTE @idx FROM books_cursor
            INTO @the_title, @the_lent_quantity, @the_year, @the_available_count;
    END

    CLOSE books_cursor;
    DEALLOCATE books_cursor;
    RETURN;
END
GO

CREATE OR ALTER FUNCTION fn_EverySecondLentBook_Relative (@min_quantity int)
RETURNS @returntable TABLE
(
    title nvarchar(100),
    lent_quantity int,
    year int,
    available_count int
)
AS
BEGIN
    DECLARE @the_title nvarchar(100),
            @the_lent_quantity int,
            @the_year int,
            @the_available_count int;

    DECLARE books_cursor CURSOR
    SCROLL DYNAMIC READ_ONLY LOCAL FOR
        SELECT b.title, SUM(l.quantity) AS lent_qua, b.year, b.available_count
        FROM Books b
        INNER JOIN Lendings l
            ON b.book_id = l.book_id
        GROUP BY b.book_id, b.title, b.year, b.available_count
        HAVING SUM(l.quantity) > @min_quantity
        ORDER BY b.book_id;

    OPEN books_cursor;

    FETCH FIRST FROM books_cursor
        INTO @the_title, @the_lent_quantity, @the_year, @the_available_count;

    WHILE @@FETCH_STATUS = 0
    BEGIN
        INSERT INTO @returntable
            VALUES (@the_title, @the_lent_quantity, @the_year, @the_available_count);

        FETCH RELATIVE 2 FROM books_cursor
            INTO @the_title, @the_lent_quantity, @the_year, @the_available_count;
    END

    CLOSE books_cursor;
    DEALLOCATE books_cursor;
    RETURN;
END
GO

CREATE OR ALTER FUNCTION fn_EverySecondLentBook_Static (@min_quantity int)
RETURNS @returntable TABLE
(
    title nvarchar(100),
    lent_quantity int,
    year int,
    available_count int
)
AS
BEGIN
    DECLARE @idx int = 1;
    DECLARE @idx_delta int = 2;

    DECLARE @the_title nvarchar(100),
            @the_lent_quantity int,
            @the_year int,
            @the_available_count int;

    DECLARE books_cursor CURSOR
    SCROLL STATIC READ_ONLY LOCAL FOR
        SELECT b.title, SUM(l.quantity) AS lent_qua, b.year, b.available_count
        FROM Books b
        INNER JOIN Lendings l
            ON b.book_id = l.book_id
        GROUP BY b.book_id, b.title, b.year, b.available_count
        HAVING SUM(l.quantity) > @min_quantity
        ORDER BY b.book_id;

    OPEN books_cursor;

    FETCH ABSOLUTE @idx FROM books_cursor
        INTO @the_title, @the_lent_quantity, @the_year, @the_available_count;

    WHILE @@FETCH_STATUS = 0
    BEGIN
        INSERT INTO @returntable
            VALUES (@the_title, @the_lent_quantity, @the_year, @the_available_count);

        SET @idx = @idx + @idx_delta;
        FETCH ABSOLUTE @idx FROM books_cursor
            INTO @the_title, @the_lent_quantity, @the_year, @the_available_count;
    END

    CLOSE books_cursor;
    DEALLOCATE books_cursor;
    RETURN;
END
GO
