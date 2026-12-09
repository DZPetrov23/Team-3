using SchoolLibrary.Data.Repositories;
using SchoolLibrary.service;
using Xunit;

namespace SchoolLibrary.Tests;

public class BookServiceTests
{
    [Fact]
    public void BorrowBook_WhenBookIsAvailable_MarksItAsBorrowed()
    {
        var repository = new InMemoryBookRepository();
        var service = new BookService(repository);

        string result = service.BorrowBook(1);

        Assert.Equal("Книгата е заета успешно.", result);
        Assert.True(repository.GetById(1)!.IsBorrowed);
    }

    [Fact]
    public void BorrowBook_WhenBookIsAlreadyBorrowed_ReturnsMessage()
    {
        var repository = new InMemoryBookRepository();
        var service = new BookService(repository);
        service.BorrowBook(1);

        string result = service.BorrowBook(1);

        Assert.Equal("Книгата вече е заета.", result);
        Assert.True(repository.GetById(1)!.IsBorrowed);
    }

    [Fact]
    public void BorrowBook_WhenBookDoesNotExist_ReturnsMessage()
    {
        var repository = new InMemoryBookRepository();
        var service = new BookService(repository);

        string result = service.BorrowBook(999);

        Assert.Equal("Книгата не е намерена.", result);
        Assert.All(repository.GetAll(), book => Assert.False(book.IsBorrowed));
    }

    [Fact]
    public void ReturnBook_WhenBookIsBorrowed_MarksItAsAvailable()
    {
        var repository = new InMemoryBookRepository();
        var service = new BookService(repository);
        service.BorrowBook(1);

        string result = service.ReturnBook(1);

        Assert.Equal("Книгата е върната успешно.", result);
        Assert.False(repository.GetById(1)!.IsBorrowed);
    }

    [Fact]
    public void Create_WhenBookDetailsAreValid_AddsBook()
    {
        var books = new InMemoryBookRepository();
        var genres = new InMemoryGenreRepository(books);
        var genreService = new GenreService(genres);
        Assert.True(genreService.Create("Роман").Success);
        var service = new BookService(books, genres);

        var result = service.Create("Новата книга", "Нов автор", 2020, 2, 1);

        Assert.True(result.Success);
        Assert.Contains(books.GetAll(), book => book.Title == "Новата книга" && book.GenreId == 1);
    }

    [Fact]
    public void Create_WhenGenreDoesNotExist_ReturnsFailure()
    {
        var books = new InMemoryBookRepository();
        var service = new BookService(books, new InMemoryGenreRepository(books));

        var result = service.Create("Новата книга", "Нов автор", DateTime.Now.Year, 1, 999);

        Assert.False(result.Success);
        Assert.Equal(3, books.GetAll().Count);
    }

    [Fact]
    public void Update_WhenBookExists_UpdatesItsDetails()
    {
        var books = new InMemoryBookRepository();
        var genres = new InMemoryGenreRepository(books);
        new GenreService(genres).Create("Роман");
        var service = new BookService(books, genres);

        var result = service.Update(1, "Ново заглавие", "Нов автор", 2020, 2, 1);

        Assert.True(result.Success);
        Assert.Equal("Ново заглавие", books.GetById(1)!.Title);
        Assert.Equal(2, books.GetById(1)!.TotalCopies);
    }

    [Fact]
    public void Delete_WhenBookHasAnActiveLoan_ReturnsFailureAndKeepsBook()
    {
        var books = new InMemoryBookRepository();
        var service = new BookService(books, new InMemoryGenreRepository(books));
        service.BorrowBook(1);

        var result = service.Delete(1);

        Assert.False(result.Success);
        Assert.NotNull(books.GetById(1));
    }

    [Fact]
    public void Delete_WhenBookHasNoActiveLoan_RemovesBook()
    {
        var books = new InMemoryBookRepository();
        var service = new BookService(books, new InMemoryGenreRepository(books));

        var result = service.Delete(1);

        Assert.True(result.Success);
        Assert.Null(books.GetById(1));
    }
}
