using System.Collections.Generic;
using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Data.Repositories
{
    public class InMemoryBookRepository : IBookRepository
    {
        private readonly List<Book> books = new List<Book>
        {
            new Book { Id = 1, Title = "Под игото", Author = "Иван Вазов", Year = 1894 },
            new Book { Id = 2, Title = "Малкият принц", Author = "Антоан дьо Сент Екзюпери", Year = 1943 },
            new Book { Id = 3, Title = "Пипи Дългото чорапче", Author = "Астрид Линдгрен", Year = 1945 }
        };

        public IReadOnlyList<Book> GetAll()
        {
            return books.AsReadOnly();
        }

        public Book? GetById(int id)
        {
            foreach (Book book in books)
            {
                if (book.Id == id)
                {
                    return book;
                }
            }

            return null;
        }

        public void Add(Book book)
        {
            book.Id = books.Count == 0 ? 1 : books.Max(existing => existing.Id) + 1;
            books.Add(book);
        }

    public void Update(Book book)
    {
        var existing = GetById(book.Id);
        if (existing is null) return;
        existing.Title = book.Title;
        existing.Author = book.Author;
        existing.Year = book.Year;
        existing.TotalCopies = book.TotalCopies;
        existing.GenreId = book.GenreId;
    }

    public void Delete(Book book) => books.RemoveAll(existing => existing.Id == book.Id);

    public int CountActiveLoans(int bookId) => GetById(bookId)?.IsBorrowed == true ? 1 : 0;
    }
}
