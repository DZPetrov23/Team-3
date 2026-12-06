using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Data.Repositories;

public class InMemoryGenreRepository : IGenreRepository
{
    private readonly List<Genre> _genres = [];
    private readonly IBookRepository _books;
    private int _nextId = 1;

    public InMemoryGenreRepository(IBookRepository books) => _books = books;

    public IReadOnlyList<Genre> GetAll() => _genres
        .Select(AttachBooks)
        .OrderBy(g => g.Name, StringComparer.CurrentCultureIgnoreCase)
        .ToList();

    public Genre? GetById(int id)
    {
        var genre = _genres.FirstOrDefault(g => g.Id == id);
        return genre is null ? null : AttachBooks(genre);
    }

    public bool NameExists(string name, int? exceptId = null) => _genres.Any(g =>
        g.Id != exceptId && string.Equals(g.Name, name, StringComparison.OrdinalIgnoreCase));

    public void Add(Genre genre)
    {
        genre.Id = _nextId++;
        _genres.Add(genre);
    }

    public void Update(Genre genre)
    {
        var existing = _genres.FirstOrDefault(g => g.Id == genre.Id);
        if (existing is not null) existing.Name = genre.Name;
    }

    public void Delete(Genre genre) => _genres.RemoveAll(g => g.Id == genre.Id);

    private Genre AttachBooks(Genre genre)
    {
        genre.Books = _books.GetAll().Where(b => b.GenreId == genre.Id).ToList();
        return genre;
    }
}
