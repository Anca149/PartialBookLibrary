using BookLibrary.Domain;

namespace BookLibrary.Application.Interfaces;

public interface IBookFilter
{
    Task<IEnumerable<Book>> ApplyAsync(IQueryable<Book> query);
}