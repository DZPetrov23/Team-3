using SchoolLibrary.Data.Models;
using SchoolLibrary.Data.Repositories;

namespace SchoolLibrary.service;

public class BookService
{
    private readonly IBookRepository _bookRepository;

    public BookService(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    public List<BookListItem> SearchBooks(string? search)
    {
        return _bookRepository.GetList(search);
    }

    public Book? GetBook(int id)
    {
        return _bookRepository.GetById(id);
    }
}