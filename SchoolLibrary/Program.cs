using SchoolLibrary.Data.Repositories;
using SchoolLibrary.service;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<IBookRepository, InMemoryBookRepository>();
builder.Services.AddSingleton<IGenreRepository, InMemoryGenreRepository>();
builder.Services.AddScoped<BookService>();
builder.Services.AddScoped<GenreService>();

var app = builder.Build();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Books}/{action=Index}/{id?}");
app.Run();
