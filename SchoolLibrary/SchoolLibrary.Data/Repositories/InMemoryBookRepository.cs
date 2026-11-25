using System.Collections.Generic;
using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Data.Repositories
{
    public class InMemoryBookRepository : IBookRepository
    {
        private readonly List<Book> books = new List<Book>
        {
            new Book { Id = 1, Title = "Под игото", Author = "Иван Вазов" },
            new Book { Id = 2, Title = "Малкият принц", Author = "Антоан дьо Сент Екзюпери" },
            new Book { Id = 3, Title = "Пипи Дългото чорапче", Author = "Астрид Линдгрен" }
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
    }
}
