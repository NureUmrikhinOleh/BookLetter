/*
    BookLetter — крок 1 з 4: структура бази даних Library.

    Створює базу Library (якщо її ще немає), таблиці з обмеженнями та тригери.
    Запускати на сервері, де бази Library ще немає (або вона порожня).

    Порядок запуску скриптів:
      01_schema.sql      — база, таблиці, тригери
      02_functions.sql   — скалярні та табличні функції
      03_procedures.sql  — збережені процедури
      04_seed_data.sql   — тестові дані
*/

IF DB_ID(N'Library') IS NULL
BEGIN
    CREATE DATABASE Library COLLATE Ukrainian_CI_AS;
END;
GO

USE Library;
GO

/* ========================= Довідники ========================= */

CREATE TABLE dbo.Authors
(
    author_id  int IDENTITY(1, 1) NOT NULL,
    name       nvarchar(50)       NOT NULL,
    surname    nvarchar(50)       NOT NULL,
    birth_year int                NULL,

    CONSTRAINT PK_Authors PRIMARY KEY (author_id),
    CONSTRAINT CK_Authors_BirthYear CHECK (birth_year > 0)
);
GO

CREATE TABLE dbo.Genres
(
    genre_id    int IDENTITY(1, 1) NOT NULL,
    name        nvarchar(50)       NOT NULL,
    information nvarchar(300)      NULL,

    CONSTRAINT PK_Genres PRIMARY KEY (genre_id),
    CONSTRAINT UQ_Genres_Name UNIQUE (name)
);
GO

CREATE TABLE dbo.Readers
(
    reader_id     int IDENTITY(1, 1) NOT NULL,
    full_name     nvarchar(100)      NOT NULL,
    phone         nvarchar(20)       NULL,
    registered_at date               NOT NULL CONSTRAINT DF_Readers_RegisteredAt DEFAULT (CONVERT(date, GETDATE())),

    CONSTRAINT PK_Readers PRIMARY KEY (reader_id)
);
GO

/* ========================= Книги ========================= */

CREATE TABLE dbo.Books
(
    book_id         int IDENTITY(1, 1) NOT NULL,
    title           nvarchar(100)      NOT NULL,
    year            int                NULL,
    total_count     int                NOT NULL,
    available_count int                NOT NULL,
    description     nvarchar(200)      NULL CONSTRAINT DF_Books_Description DEFAULT (N'Немає'),

    CONSTRAINT PK_Books PRIMARY KEY (book_id),
    CONSTRAINT CK_Books_Year CHECK (year > 0),
    CONSTRAINT CK_Books_TotalCount CHECK (total_count >= 0),
    CONSTRAINT CK_Books_AvailableCount CHECK (available_count >= 0),
    CONSTRAINT CK_Books_AvailableNotAboveTotal CHECK (total_count >= available_count)
);
GO

CREATE TABLE dbo.Books_Authors
(
    book_id   int NOT NULL,
    author_id int NOT NULL,

    CONSTRAINT PK_Books_Authors PRIMARY KEY (book_id, author_id),
    CONSTRAINT FK_Books_Authors_Books FOREIGN KEY (book_id) REFERENCES dbo.Books (book_id) ON DELETE CASCADE,
    CONSTRAINT FK_Books_Authors_Authors FOREIGN KEY (author_id) REFERENCES dbo.Authors (author_id) ON DELETE CASCADE
);
GO

CREATE TABLE dbo.Books_Genres
(
    book_id  int NOT NULL,
    genre_id int NOT NULL,

    CONSTRAINT PK_Books_Genres PRIMARY KEY (book_id, genre_id),
    CONSTRAINT FK_Books_Genres_Books FOREIGN KEY (book_id) REFERENCES dbo.Books (book_id) ON DELETE CASCADE,
    CONSTRAINT FK_Books_Genres_Genres FOREIGN KEY (genre_id) REFERENCES dbo.Genres (genre_id) ON DELETE CASCADE
);
GO

/* ========================= Видачі ========================= */

CREATE TABLE dbo.Lendings
(
    lending_id   int IDENTITY(1, 1) NOT NULL,
    ticket_no    int                NOT NULL,
    book_id      int                NOT NULL,
    reader_id    int                NOT NULL,
    quantity     int                NOT NULL CONSTRAINT DF_Lendings_Quantity DEFAULT (1),
    lending_date date               NOT NULL CONSTRAINT DF_Lendings_LendingDate DEFAULT (CONVERT(date, GETDATE())),
    due_date     date               NOT NULL,
    return_date  date               NULL,

    CONSTRAINT PK_Lendings PRIMARY KEY (lending_id),
    CONSTRAINT FK_Lendings_Books FOREIGN KEY (book_id) REFERENCES dbo.Books (book_id),
    CONSTRAINT FK_Lendings_Readers FOREIGN KEY (reader_id) REFERENCES dbo.Readers (reader_id),
    CONSTRAINT CK_Lendings_Quantity CHECK (quantity > 0),
    CONSTRAINT CK_Lendings_Dates CHECK (due_date >= lending_date),
    CONSTRAINT CK_Lendings_Return CHECK (return_date IS NULL OR return_date >= lending_date)
);
GO

/* ========================= Журнали (заповнюють тригери) ========================= */

CREATE TABLE dbo.LendingsLogs
(
    log_id      int IDENTITY(1, 1) NOT NULL,
    lending_id  int                NOT NULL,
    modify_date datetime           NOT NULL,
    user_name   nvarchar(100)      NOT NULL,

    CONSTRAINT PK_LendingsLogs PRIMARY KEY (log_id)
);
GO

CREATE TABLE dbo.BooksAccessLogs
(
    log_id       int IDENTITY(1, 1) NOT NULL,
    attempt_time datetime           NOT NULL,
    user_name    nvarchar(100)      NOT NULL,
    operation    nvarchar(10)       NOT NULL,
    book_title   nvarchar(100)      NULL,
    reason       nvarchar(200)      NOT NULL,

    CONSTRAINT PK_BooksAccessLogs PRIMARY KEY (log_id)
);
GO

/* ========================= Тригери ========================= */

CREATE OR ALTER TRIGGER tr_Books_WorkingTimeGuard
ON Books
INSTEAD OF INSERT
AS
BEGIN
	SET NOCOUNT ON;
	IF NOT EXISTS (SELECT 1 FROM inserted) RETURN;

	DECLARE @now datetime = GETDATE();
	DECLARE @dow int = (DATEPART(dw, @now) + @@DATEFIRST - 1) % 7;
	DECLARE @hour int = DATEPART(hour, @now);

	IF @dow IN (0, 6) OR @hour < 8 OR @hour >= 17
	BEGIN
		DECLARE @reason nvarchar(200) =
			CASE WHEN @dow IN (0, 6) THEN N'Вихідний день'
			ELSE N'Поза робочими годинами (08:00-17:00)' END;
		DECLARE @attempts TABLE (title nvarchar(100));
		INSERT @attempts (title) SELECT title FROM inserted;

		ROLLBACK TRANSACTION;

		INSERT BooksAccessLogs (attempt_time, user_name, operation, book_title, reason)
		SELECT @now, SUSER_SNAME(), N'INSERT', title, @reason FROM @attempts;

		DECLARE @msg nvarchar(1000) = CONCAT(N'Додавання книг заборонено: ', @reason,
			N' (', FORMAT(@now, 'dd.MM.yyyy HH:mm'), N'). Спробу записано в журнал BooksAccessLogs.');
		THROW 50002, @msg, 1;
	END

	INSERT INTO Books (title, year, total_count, available_count, description)
	SELECT title, year, total_count, available_count, ISNULL(description, N'Немає')
	FROM inserted;
END
GO

CREATE OR ALTER TRIGGER tr_Lendings_Stock
ON Lendings
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @op nvarchar(6) =
		CASE WHEN EXISTS (SELECT 1 FROM inserted) AND EXISTS (SELECT 1 FROM deleted) THEN N'UPDATE'
			 WHEN EXISTS (SELECT 1 FROM inserted) THEN N'INSERT'
			 WHEN EXISTS (SELECT 1 FROM deleted) THEN N'DELETE' END;
	IF @op IS NULL RETURN;

	-- Скільки примірників кожної книги "пішло на руки" (+) або повернулося (-).
	-- Неповернута видача (return_date IS NULL) займає quantity примірників.
	DECLARE @delta TABLE (book_id int PRIMARY KEY, taken int NOT NULL);
	INSERT @delta (book_id, taken)
	SELECT book_id, SUM(qty)
	FROM (SELECT book_id, quantity AS qty FROM inserted WHERE return_date IS NULL
		UNION ALL
		SELECT book_id, -quantity FROM deleted WHERE return_date IS NULL) x
	GROUP BY book_id
	HAVING SUM(qty) <> 0;

	IF EXISTS (SELECT 1 FROM @delta d JOIN dbo.Books b ON b.book_id = d.book_id
			WHERE b.available_count - d.taken < 0)
	BEGIN
		DECLARE @msg nvarchar(2000);
		SELECT TOP (1) @msg = CONCAT(N'Недостатньо примірників книги "', b.title, N'" (id ', b.book_id,
		N'): доступно ', b.available_count, N', потрібно ', d.taken, N'.')
		FROM @delta d JOIN Books b ON b.book_id = d.book_id
		WHERE b.available_count - d.taken < 0;
		THROW 50010, @msg, 1; -- у тригері XACT_ABORT = ON, вся транзакція відкочується
	END

	UPDATE b SET b.available_count = b.available_count - d.taken
	FROM dbo.Books b JOIN @delta d ON d.book_id = b.book_id;
END
GO

CREATE OR ALTER TRIGGER dbo.tr_Lendings_GenreInfo
ON dbo.Lendings
AFTER INSERT
AS
BEGIN
	SET NOCOUNT ON;
	IF NOT EXISTS (SELECT 1 FROM inserted) RETURN;

	DECLARE @info nvarchar(100) = N'У жанрі видано більше 10 різних книг';

	UPDATE g
	SET g.information = CASE WHEN g.information IS NULL OR g.information = N''
		THEN @info
		ELSE g.information + N'; ' + @info END
	FROM dbo.Genres g
	WHERE g.genre_id IN (SELECT bg.genre_id
		FROM inserted i
		JOIN dbo.Books_Genres bg ON bg.book_id = i.book_id)
	AND ISNULL(g.information, N'') NOT LIKE N'%' + @info + N'%'
	AND (SELECT COUNT(DISTINCT l.book_id)
		FROM dbo.Lendings l
		JOIN dbo.Books_Genres bg ON bg.book_id = l.book_id
		WHERE bg.genre_id = g.genre_id) >= 10;
END
GO

CREATE OR ALTER TRIGGER tr_LendingsLogging
ON Lendings
AFTER UPDATE
AS
BEGIN
	INSERT LendingsLogs (lending_id, modify_date, user_name)
	VALUES ((SELECT lending_id FROM inserted), GETDATE(), SUSER_SNAME());
END
GO
