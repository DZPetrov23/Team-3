using Microsoft.AspNetCore.Mvc;
using SchoolLibrary.service;

namespace SchoolLibrary.UI.Controllers;

public class BooksController : Controller
{
    private readonly BookService _service;

    public BooksController(BookService service)
    {
        _service = service;
    }

    public IActionResult Index(string? search)
    {
        var books = _service.GetAllBooks();
        if (!string.IsNullOrWhiteSpace(search))
            books = books.Where(book => book.Title.Contains(search, StringComparison.OrdinalIgnoreCase)
                || book.Author.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();
        ViewData["Search"] = search;
        return View(books);
    }

    public IActionResult Details(int id)
    {
        var book = _service.GetBook(id);
        return book is null ? NotFound() : View(book);
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(string title, string author)
    {
        TempData["Message"] = _service.AddBook(title, author);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Borrow(int id)
    {
        TempData["Message"] = _service.BorrowBook(id);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Return(int id)
    {
        TempData["Message"] = _service.ReturnBook(id);
        return RedirectToAction(nameof(Index));
    }
}
