using SchoolLibrary.Data.Models;
using SchoolLibrary.Data.Repositories;

namespace SchoolLibrary.service;

public class BookService
{
    private readonly IBookRepository _bookRepository;
    private readonly IGenreRepository _genreRepository;

    public BookService(IBookRepository repository, IGenreRepository genreRepository)
    {
        _bookRepository = repository;
        _genreRepository = genreRepository;
    }

    public BookService(IBookRepository repository) : this(repository, new InMemoryGenreRepository(repository)) { }

    public IReadOnlyList<Book> GetAllBooks() => _bookRepository.GetAll();
    public Book? GetBook(int id)
    {
        var book = _bookRepository.GetById(id);
        if (book is not null) book.Genre = _genreRepository.GetById(book.GenreId);
        return book;
    }

    public OperationResult Create(string? title, string? author, int year, int totalCopies, int genreId)
    {
        var validation = ValidateBook(title, author, year, totalCopies, genreId);
        if (validation is not null) return validation;
        _bookRepository.Add(new Book { Title = title!.Trim(), Author = author!.Trim(), Year = year, TotalCopies = totalCopies, GenreId = genreId });
        return OperationResult.Ok("Книгата е добавена успешно.");
    }

    public OperationResult Update(int id, string? title, string? author, int year, int totalCopies, int genreId)
    {
        var book = _bookRepository.GetById(id);
        if (book is null) return OperationResult.Fail("Книгата не е намерена.");
        var validation = ValidateBook(title, author, year, totalCopies, genreId);
        if (validation is not null) return validation;
        if (totalCopies < _bookRepository.CountActiveLoans(id))
            return OperationResult.Fail("Броят копия не може да е по-малък от броя на заетите копия.");
        book.Title = title!.Trim(); book.Author = author!.Trim(); book.Year = year; book.TotalCopies = totalCopies; book.GenreId = genreId;
        _bookRepository.Update(book);
        return OperationResult.Ok("Книгата е редактирана успешно.");
    }

    public OperationResult Delete(int id)
    {
        var book = _bookRepository.GetById(id);
        if (book is null) return OperationResult.Fail("Книгата не е намерена.");
        if (_bookRepository.CountActiveLoans(id) > 0) return OperationResult.Fail("Книга с невърнато заемане не може да бъде изтрита.");
        _bookRepository.Delete(book);
        return OperationResult.Ok("Книгата е изтрита успешно.");
    }

    private OperationResult? ValidateBook(string? title, string? author, int year, int totalCopies, int genreId)
    {
        if (string.IsNullOrWhiteSpace(title)) return OperationResult.Fail("Заглавието е задължително.");
        if (string.IsNullOrWhiteSpace(author)) return OperationResult.Fail("Авторът е задължителен.");
        if (year < 1450 || year > DateTime.Now.Year) return OperationResult.Fail($"Годината трябва да е между 1450 и {DateTime.Now.Year}.");
        if (totalCopies < 1) return OperationResult.Fail("Трябва да има поне 1 копие.");
        if (_genreRepository.GetById(genreId) is null) return OperationResult.Fail("Избраният жанр не съществува.");
        return null;
    }

    public string AddBook(string title, string author)
    {
        if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(author)) return "Заглавието и авторът са задължителни.";
        _bookRepository.Add(new Book { Title = title.Trim(), Author = author.Trim() });
        return "Книгата е добавена успешно.";
    }

    public string BorrowBook(int id)
    {
        Book? book = _bookRepository.GetById(id);
        if (book == null) return "Книгата не е намерена.";
        if (book.IsBorrowed) return "Книгата вече е заета.";
        book.IsBorrowed = true;
        return "Книгата е заета успешно.";
    }

    public string ReturnBook(int id)
    {
        Book? book = _bookRepository.GetById(id);
        if (book == null) return "Книгата не е намерена.";
        if (!book.IsBorrowed) return "Книгата не е заета.";
        book.IsBorrowed = false;
        return "Книгата е върната успешно.";
    }
}
