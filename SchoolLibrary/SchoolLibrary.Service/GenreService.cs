using SchoolLibrary.Data.Models;
using SchoolLibrary.Data.Repositories;

namespace SchoolLibrary.service;

public class GenreService(IGenreRepository repository)
{
    public IReadOnlyList<Genre> GetAll() => repository.GetAll();
    public Genre? GetById(int id) => repository.GetById(id);

    public OperationResult Create(string? name)
    {
        var validation = ValidateName(name);
        if (validation is not null) return validation;
        var normalized = name!.Trim();
        if (repository.NameExists(normalized)) return OperationResult.Fail("Вече съществува жанр с това име.");
        repository.Add(new Genre { Name = normalized });
        return OperationResult.Ok("Жанрът е добавен успешно.");
    }

    public OperationResult Rename(int id, string? name)
    {
        var genre = repository.GetById(id);
        if (genre is null) return OperationResult.Fail("Жанрът не е намерен.");
        var validation = ValidateName(name);
        if (validation is not null) return validation;
        var normalized = name!.Trim();
        if (repository.NameExists(normalized, id)) return OperationResult.Fail("Вече съществува жанр с това име.");
        genre.Name = normalized;
        repository.Update(genre);
        return OperationResult.Ok("Жанрът е преименуван успешно.");
    }

    public OperationResult Delete(int id)
    {
        var genre = repository.GetById(id);
        if (genre is null) return OperationResult.Fail("Жанрът не е намерен.");
        if (genre.Books.Count > 0) return OperationResult.Fail($"Жанрът не може да бъде изтрит, защото съдържа {genre.Books.Count} книги.");
        repository.Delete(genre);
        return OperationResult.Ok("Жанрът е изтрит успешно.");
    }

    private static OperationResult? ValidateName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name)) return OperationResult.Fail("Името на жанра е задължително.");
        if (name.Trim().Length > 50) return OperationResult.Fail("Името на жанра трябва да е до 50 символа.");
        return null;
    }
}
