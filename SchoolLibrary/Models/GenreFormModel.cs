using System.ComponentModel.DataAnnotations;

namespace SchoolLibrary.UI.Models;

public class GenreFormModel
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Името на жанра е задължително.")]
    [StringLength(50, ErrorMessage = "Името на жанра трябва да е до 50 символа.")]
    public string Name { get; set; } = string.Empty;
}
