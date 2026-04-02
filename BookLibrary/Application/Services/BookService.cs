using BookLibrary.Application.Interfaces;
using BookLibrary.Domain;
using Microsoft.EntityFrameworkCore;

namespace BookLibrary.Application.Services;

public class BookService : IBookService
{
    private readonly IBookRepository _books;

    public BookService(IBookRepository books)
    {
        _books = books;
    }

    public async Task AddBookAsync(string title, string author, decimal price, int categoryId)
    {
        var book = new Book(title, author, price, categoryId);
        await _books.AddAsync(book);
        await _books.SaveChangesAsync();
    }

    public async Task<IEnumerable<Book>> GetAllAsync()
    {
        return await _books.Query().ToListAsync();
    }

    public async Task BorrowBookAsync(int id, string userName)
    {
        var book = await _books.GetByIdAsync(id);
        if (book == null)
            throw new InvalidOperationException("Book not found.");

        if (book.IsBorrowed)
            throw new InvalidOperationException("Book not available.");

        book.Borrow(userName);
        await _books.SaveChangesAsync();
    }

    public async Task<IEnumerable<Book>> ApplyFilterAsync(IBookFilter filter)
    {
        return await filter.ApplyAsync(_books.Query());
    }

    public async Task<IEnumerable<Book>> OrderByTitleAsync(bool ascending)
    {
        return await (ascending
            ? _books.Query().OrderBy(b => b.Title)
            : _books.Query().OrderByDescending(b => b.Title))
            .ToListAsync();
    }

    public async Task<IEnumerable<IGrouping<string, Book>>> GroupByCategoryAsync()
    {
        return await _books.Query()
            .GroupBy(b => b.Category.Name)
            .ToListAsync();
    }

    public async Task<IEnumerable<Book>> GetBorrowedByUserAsync(string userName)
    {
        return await _books.Query()
            .Where(b => b.IsBorrowed && b.BorrowerName == userName)
            .ToListAsync();
    }
}