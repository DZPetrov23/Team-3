using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Data;

public class LibraryDbContext : DbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options)
    {
    }

    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Reader> Readers => Set<Reader>();
    public DbSet<Loan> Loans => Set<Loan>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Genre>(genre =>
        {
            genre.Property(g => g.Name).IsRequired().HasMaxLength(50);
            genre.HasIndex(g => g.Name).IsUnique();
        });

        modelBuilder.Entity<Book>(book =>
        {
            book.Property(b => b.Title).IsRequired().HasMaxLength(200);
            book.Property(b => b.Author).IsRequired().HasMaxLength(100);
            book.ToTable(t => t.HasCheckConstraint("CK_Books_TotalCopies", "[TotalCopies] >= 1"));

            // Жанр, в който има книги, не може да бъде изтрит.
            book.HasOne(b => b.Genre)
                .WithMany(g => g.Books)
                .HasForeignKey(b => b.GenreId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Reader>(reader =>
        {
            reader.Property(r => r.FirstName).IsRequired().HasMaxLength(50);
            reader.Property(r => r.LastName).IsRequired().HasMaxLength(50);
            reader.Property(r => r.Grade).IsRequired().HasMaxLength(5);
            reader.Property(r => r.Email).HasMaxLength(256);
            reader.Ignore(r => r.FullName);
        });

        modelBuilder.Entity<Loan>(loan =>
        {
            loan.ToTable(t => t.HasCheckConstraint("CK_Loans_DueDate", "[DueDate] >= [LoanDate]"));
            loan.HasOne(l => l.Book).WithMany(b => b.Loans).HasForeignKey(l => l.BookId);
            loan.HasOne(l => l.Reader).WithMany(r => r.Loans).HasForeignKey(l => l.ReaderId);
        });

        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Genre>().HasData(
            new Genre { Id = 1, Name = "Роман" },
            new Genre { Id = 2, Name = "Поезия" },
            new Genre { Id = 3, Name = "Детска литература" },
            new Genre { Id = 4, Name = "Фантастика" });

        modelBuilder.Entity<Book>().HasData(
            new Book { Id = 1, Title = "Под игото", Author = "Иван Вазов", Year = 1894, TotalCopies = 3, GenreId = 1 },
            new Book { Id = 2, Title = "Тютюн", Author = "Димитър Димов", Year = 1951, TotalCopies = 2, GenreId = 1 },
            new Book { Id = 3, Title = "Железният светилник", Author = "Димитър Талев", Year = 1952, TotalCopies = 2, GenreId = 1 },
            new Book { Id = 4, Title = "Стихотворения", Author = "Христо Ботев", Year = 1875, TotalCopies = 4, GenreId = 2 },
            new Book { Id = 5, Title = "Епопея на забравените", Author = "Иван Вазов", Year = 1884, TotalCopies = 2, GenreId = 2 },
            new Book { Id = 6, Title = "Малкият принц", Author = "Антоан дьо Сент Екзюпери", Year = 1943, TotalCopies = 1, GenreId = 3 },
            new Book { Id = 7, Title = "Пипи Дългото чорапче", Author = "Астрид Линдгрен", Year = 1945, TotalCopies = 2, GenreId = 3 },
            new Book { Id = 8, Title = "Хари Потър и философският камък", Author = "Джоан Роулинг", Year = 1997, TotalCopies = 3, GenreId = 3 },
            new Book { Id = 9, Title = "Дюн", Author = "Франк Хърбърт", Year = 1965, TotalCopies = 2, GenreId = 4 },
            new Book { Id = 10, Title = "Фондацията", Author = "Айзък Азимов", Year = 1951, TotalCopies = 1, GenreId = 4 });

        modelBuilder.Entity<Reader>().HasData(
            new Reader { Id = 1, FirstName = "Мария", LastName = "Иванова", Grade = "11А", Email = "maria.ivanova@school.bg" },
            new Reader { Id = 2, FirstName = "Георги", LastName = "Петров", Grade = "10Б", Email = null },
            new Reader { Id = 3, FirstName = "Елена", LastName = "Димитрова", Grade = "9В", Email = "elena.dimitrova@school.bg" },
            new Reader { Id = 4, FirstName = "Николай", LastName = "Стоянов", Grade = "12А", Email = null },
            new Reader { Id = 5, FirstName = "Виктория", LastName = "Колева", Grade = "8Г", Email = "viktoria.koleva@school.bg" });

        modelBuilder.Entity<Loan>().HasData(
            // активно заемане: единственото копие на „Малкият принц“ е заето
            new Loan { Id = 1, BookId = 6, ReaderId = 1, LoanDate = new DateTime(2026, 12, 1), DueDate = new DateTime(2027, 1, 15), ReturnDate = null },
            // просрочено заемане: срокът е минал, книгата не е върната
            new Loan { Id = 2, BookId = 1, ReaderId = 2, LoanDate = new DateTime(2026, 10, 1), DueDate = new DateTime(2026, 10, 31), ReturnDate = null },
            // върнато заемане
            new Loan { Id = 3, BookId = 9, ReaderId = 3, LoanDate = new DateTime(2026, 9, 10), DueDate = new DateTime(2026, 10, 10), ReturnDate = new DateTime(2026, 10, 5) });
    }
}
