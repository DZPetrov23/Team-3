using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Data;
using SchoolLibrary.Data.Repositories;
using SchoolLibrary.service;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<LibraryDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Library")));

builder.Services.AddScoped<IBookRepository, EfBookRepository>();
builder.Services.AddScoped<IGenreRepository, EfGenreRepository>();
builder.Services.AddScoped<BookService>();
builder.Services.AddScoped<GenreService>();

var app = builder.Build();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Books}/{action=Index}/{id?}");
app.Run();
