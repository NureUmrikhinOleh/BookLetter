USE Library;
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

/* ---------- Перевірка ----------
SELECT dbo.cntOfAuthors(2000, N'Програмування');   -- 2
SELECT dbo.cntOfAuthors(2000, N'Немає такого');    -- Інформація відсутня
*/
