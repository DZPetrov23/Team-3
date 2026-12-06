using Microsoft.AspNetCore.Mvc;
using SchoolLibrary.service;
using SchoolLibrary.UI.Models;

namespace SchoolLibrary.UI.Controllers;

public class GenresController(GenreService service) : AppController
{
    public IActionResult Index() => View(service.GetAll());
    [HttpGet] public IActionResult Create() => View(new GenreFormModel());
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Create(GenreFormModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var result = service.Create(model.Name); Notify(result);
        if (result.Success) return RedirectToAction(nameof(Index));
        ModelState.AddModelError(nameof(model.Name), result.Message); return View(model);
    }
    [HttpGet] public IActionResult Edit(int id) { var genre = service.GetById(id); return genre is null ? NotFound() : View(new GenreFormModel { Id = genre.Id, Name = genre.Name }); }
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Edit(GenreFormModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var result = service.Rename(model.Id, model.Name); Notify(result);
        if (result.Success) return RedirectToAction(nameof(Index));
        ModelState.AddModelError(nameof(model.Name), result.Message); return View(model);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var result = service.Delete(id); Notify(result); return RedirectToAction(nameof(Index));
    }
}
