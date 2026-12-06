using System.ComponentModel.DataAnnotations;

namespace SchoolLibrary.UI.Models;

public class BookFormModel
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Заглавието е задължително.")]
    public string Title { get; set; } = string.Empty;
    [Required(ErrorMessage = "Авторът е задължителен.")]
    public string Author { get; set; } = string.Empty;
    [Range(1450, 9999, ErrorMessage = "Годината трябва да е от 1450 до текущата година.")]
    public int Year { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Трябва да има поне 1 копие.")]
    public int TotalCopies { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Изберете жанр.")]
    public int GenreId { get; set; }
}
