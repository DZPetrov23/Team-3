using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SchoolLibrary.Data.Models;
using SchoolLibrary.service;
using SchoolLibrary.UI.Models;

namespace SchoolLibrary.UI.Controllers;

public class BooksController : AppController
{
    private readonly BookService _service;
    private readonly GenreService _genres;

    public BooksController(BookService service, GenreService genres) { _service = service; _genres = genres; }

    public IActionResult Index(string? search)
    {
        var books = _service.GetAllBooks();
        if (!string.IsNullOrWhiteSpace(search)) books = books.Where(b => b.Title.Contains(search, StringComparison.OrdinalIgnoreCase) || b.Author.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();
        ViewData["Search"] = search;
        return View(books);
    }

    public IActionResult Details(int id) { var book = _service.GetBook(id); return book is null ? NotFound() : View(book); }

    [HttpGet]
    public IActionResult Create()
    {
        LoadGenres();
        return View(new BookFormModel { Year = DateTime.Now.Year, TotalCopies = 1 });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Create(BookFormModel model)
    {
        if (ModelState.IsValid)
        {
            var result = _service.Create(model.Title, model.Author, model.Year, model.TotalCopies, model.GenreId);
            if (result.Success) { Notify(result); return RedirectToAction(nameof(Index)); }
            ModelState.AddModelError(string.Empty, result.Message);
        }
        LoadGenres(); return View(model);
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var book = _service.GetBook(id); if (book is null) return NotFound();
        LoadGenres();
        return View(new BookFormModel { Id = book.Id, Title = book.Title, Author = book.Author, Year = book.Year, TotalCopies = book.TotalCopies, GenreId = book.GenreId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Edit(BookFormModel model)
    {
        if (ModelState.IsValid)
        {
            var result = _service.Update(model.Id, model.Title, model.Author, model.Year, model.TotalCopies, model.GenreId);
            if (result.Success) { Notify(result); return RedirectToAction(nameof(Details), new { id = model.Id }); }
            ModelState.AddModelError(string.Empty, result.Message);
        }
        LoadGenres(); return View(model);
    }

    [HttpGet]
    public IActionResult Delete(int id) { var book = _service.GetBook(id); return book is null ? NotFound() : View(book); }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        var result = _service.Delete(id); Notify(result);
        return RedirectToAction(result.Success ? nameof(Index) : nameof(Delete), result.Success ? null : new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Borrow(int id) { TempData["Message"] = _service.BorrowBook(id); TempData["MessageType"] = "success"; return RedirectToAction(nameof(Index)); }
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Return(int id) { TempData["Message"] = _service.ReturnBook(id); TempData["MessageType"] = "success"; return RedirectToAction(nameof(Index)); }

    private void LoadGenres() => ViewBag.Genres = new SelectList(_genres.GetAll(), "Id", "Name");
}
