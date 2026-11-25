using SchoolLibrary.Data.Models;
using SchoolLibrary.Data.Repositories;

namespace SchoolLibrary.service
{
    public class BookService
    {
        private readonly IBookRepository _bookRepository;

        public BookService(IBookRepository repository)
        {
            _bookRepository = repository;
        }

        public IReadOnlyList<Book> GetAllBooks()
        {
            return _bookRepository.GetAll();
        }

        public Book? GetBook(int id) => _bookRepository.GetById(id);

        public string AddBook(string title, string author)
        {
            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(author))
                return "Заглавието и авторът са задължителни.";

            _bookRepository.Add(new Book { Title = title.Trim(), Author = author.Trim() });
            return "Книгата е добавена успешно.";
        }

        public string BorrowBook(int id)
        {
            Book? book = _bookRepository.GetById(id);

            if (book == null)
            {
                return "Книгата не е намерена.";
            }

            if (book.IsBorrowed)
            {
                return "Книгата вече е заета.";
            }

            book.IsBorrowed = true;
            return "Книгата е заета успешно.";
        }

        public string ReturnBook(int id)
        {
            Book? book = _bookRepository.GetById(id);

            if (book == null)
            {
                return "Книгата не е намерена.";
            }

            if (!book.IsBorrowed)
            {
                return "Книгата не е заета.";
            }

            book.IsBorrowed = false;
            return "Книгата е върната успешно.";
        }
    }
}
