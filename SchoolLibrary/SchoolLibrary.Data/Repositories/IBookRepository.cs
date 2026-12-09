namespace SchoolLibrary.Data.Repositories;
using System.Collections.Generic;
using SchoolLibrary.Data.Models;

public interface IBookRepository
{
    IReadOnlyList<Book> GetAll();
    Book? GetById(int id);
    void Add(Book book);
    void Update(Book book);
    void Delete(Book book);
    int CountActiveLoans(int bookId);
}
