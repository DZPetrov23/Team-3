namespace SchoolLibrary.Data.Models;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public int Year { get; set; } = DateTime.Now.Year;
    public int TotalCopies { get; set; } = 1;
    public int GenreId { get; set; }
    public Genre? Genre { get; set; }
    public bool IsBorrowed { get; set; }
}
