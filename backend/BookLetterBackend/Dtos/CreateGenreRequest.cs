using System.ComponentModel.DataAnnotations;

namespace BookLetterBackend.Dtos;

/// <summary>
/// Параметри процедури dbo.insertGenre.
/// </summary>
/// <param name="Name">Назва жанру (до 50 символів, як параметр @new_name процедури).</param>
public record CreateGenreRequest(
    [Required(AllowEmptyStrings = false, ErrorMessage = "Вкажіть назву жанру.")]
    [StringLength(50, ErrorMessage = "Назва жанру не може бути довшою за 50 символів.")]
    string Name);
