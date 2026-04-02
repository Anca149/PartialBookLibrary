using BookLibrary.Domain;

namespace BookLibrary.Application.Interfaces;

public interface IBookRepository
{
    Task<Book?> GetByIdAsync(int id);
    Task AddAsync(Book book);
    IQueryable<Book> Query();
    Task SaveChangesAsync();
}