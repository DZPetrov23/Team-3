using Microsoft.AspNetCore.Mvc;
using SchoolLibrary.service;

namespace SchoolLibrary.UI.Controllers;

public class BooksController : AppController
{
    private readonly BookService _service;

    public BooksController(BookService service)
    {
        _service = service;
    }

    public IActionResult Index(string? search)
    {
        var books = _service.SearchBooks(search);
        ViewData["Search"] = search;
        return View(books);
    }

    public IActionResult Details(int id)
    {
        var book = _service.GetBook(id);
        if (book == null)
        {
            return NotFound();
        }

        return View(book);
    }
}