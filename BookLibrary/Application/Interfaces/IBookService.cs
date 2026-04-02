using BookLibrary.Domain;

namespace BookLibrary.Application.Interfaces;

public interface IBookService
{
    Task AddBookAsync(string title, string author, decimal price, int categoryId);
    Task<IEnumerable<Book>> GetAllAsync();
    Task BorrowBookAsync(int id, string userName);
    Task<IEnumerable<Book>> ApplyFilterAsync(IBookFilter filter);
    Task<IEnumerable<Book>> OrderByTitleAsync(bool ascending);
    Task<IEnumerable<IGrouping<string, Book>>> GroupByCategoryAsync();
    Task<IEnumerable<Book>> GetBorrowedByUserAsync(string userName);
}