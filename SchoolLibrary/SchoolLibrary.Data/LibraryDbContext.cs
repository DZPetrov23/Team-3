using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Data;

public class LibraryDbContext : DbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options)
        : base(options)
    {
    }

    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Reader> Readers => Set<Reader>();
    public DbSet<Loan> Loans => Set<Loan>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Genre>(entity =>
        {
            entity.Property(g => g.Name)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasIndex(g => g.Name)
                .IsUnique();
        });

        modelBuilder.Entity<Book>(entity =>
        {
            entity.Property(b => b.Title)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(b => b.Author)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(b => b.TotalCopies)
                .IsRequired();

            entity.ToTable(t => t.HasCheckConstraint("CK_Book_TotalCopies", "[TotalCopies] >= 1"));

            entity.HasOne(b => b.Genre)
                .WithMany(g => g.Books)
                .HasForeignKey(b => b.GenreId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Reader>(entity =>
        {
            entity.Property(r => r.FirstName)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(r => r.LastName)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(r => r.Grade)
                .IsRequired()
                .HasMaxLength(5);

            entity.Property(r => r.Email)
                .HasMaxLength(256);
        });

        modelBuilder.Entity<Loan>(entity =>
        {
            entity.ToTable(t => t.HasCheckConstraint("CK_Loan_DueDate", "[DueDate] >= [LoanDate]"));

            entity.HasOne(l => l.Book)
                .WithMany(b => b.Loans)
                .HasForeignKey(l => l.BookId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(l => l.Reader)
                .WithMany(r => r.Loans)
                .HasForeignKey(l => l.ReaderId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // 4 жанра
        modelBuilder.Entity<Genre>().HasData(
            new Genre { Id = 1, Name = "Българска литература" },
            new Genre { Id = 2, Name = "Фантастика" },
            new Genre { Id = 3, Name = "История" },
            new Genre { Id = 4, Name = "Технологии" }
        );

        // 10 книги (книга 10 е с 1 копие и е заета)
        modelBuilder.Entity<Book>().HasData(
            new Book { Id = 1, Title = "Под игото", Author = "Иван Вазов", Year = 1894, TotalCopies = 4, GenreId = 1 },
            new Book { Id = 2, Title = "Тютюн", Author = "Димитър Димов", Year = 1951, TotalCopies = 3, GenreId = 1 },
            new Book { Id = 3, Title = "Железният светилник", Author = "Димитър Талев", Year = 1952, TotalCopies = 2, GenreId = 1 },
            new Book { Id = 4, Title = "Дюн", Author = "Франк Хърбърт", Year = 1965, TotalCopies = 3, GenreId = 2 },
            new Book { Id = 5, Title = "1984", Author = "Джордж Оруел", Year = 1949, TotalCopies = 3, GenreId = 2 },
            new Book { Id = 6, Title = "Фондацията", Author = "Айзък Азимов", Year = 1951, TotalCopies = 2, GenreId = 2 },
            new Book { Id = 7, Title = "Кратка история на почти всичко", Author = "Бил Брайсън", Year = 2003, TotalCopies = 2, GenreId = 3 },
            new Book { Id = 8, Title = "Sapiens: Кратка история на човечеството", Author = "Ювал Ноа Харари", Year = 2011, TotalCopies = 3, GenreId = 3 },
            new Book { Id = 9, Title = "Чист код", Author = "Робърт Мартин", Year = 2008, TotalCopies = 2, GenreId = 4 },
            new Book { Id = 10, Title = "Принципи на мрежовата сигурност", Author = "Уилям Сталингс", Year = 2017, TotalCopies = 1, GenreId = 4 }
        );

        // 5 читатели
        modelBuilder.Entity<Reader>().HasData(
            new Reader { Id = 1, FirstName = "Николай", LastName = "Димитров", Grade = "11В", Email = "nikolay.d@example.bg" },
            new Reader { Id = 2, FirstName = "Елена", LastName = "Георгиева", Grade = "11А", Email = "elena.g@example.bg" },
            new Reader { Id = 3, FirstName = "Мартин", LastName = "Стоянов", Grade = "10Б", Email = null },
            new Reader { Id = 4, FirstName = "Виктория", LastName = "Петрова", Grade = "12А", Email = "viktoria.p@example.bg" },
            new Reader { Id = 5, FirstName = "Калоян", LastName = "Иванов", Grade = "9В", Email = null }
        );

        // 3 заемания: 1 активно (книга 10), 1 просрочено (книга 4), 1 върнато (книга 1)
        modelBuilder.Entity<Loan>().HasData(
            new Loan
            {
                Id = 1,
                BookId = 10,
                ReaderId = 1,
                LoanDate = new DateTime(2026, 12, 1),
                DueDate = new DateTime(2026, 12, 20),
                ReturnDate = null
            },
            new Loan
            {
                Id = 2,
                BookId = 4,
                ReaderId = 2,
                LoanDate = new DateTime(2026, 10, 15),
                DueDate = new DateTime(2026, 11, 1),
                ReturnDate = null
            },
            new Loan
            {
                Id = 3,
                BookId = 1,
                ReaderId = 3,
                LoanDate = new DateTime(2026, 9, 10),
                DueDate = new DateTime(2026, 9, 24),
                ReturnDate = new DateTime(2026, 9, 22)
            }
        );
    }
}