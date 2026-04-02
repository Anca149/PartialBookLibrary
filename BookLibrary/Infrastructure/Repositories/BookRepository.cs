using BookLibrary.Application.Interfaces;
using BookLibrary.Domain;
using BookLibrary.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BookLibrary.Infrastructure.Repositories;

public class BookRepository : IBookRepository
{
    private readonly LibraryDbContext _ctx;

    public BookRepository(LibraryDbContext ctx)
    {
        _ctx = ctx;
    }

    public IQueryable<Book> Query() =>
        _ctx.Books.Include(b => b.Category);

    public async Task<Book?> GetByIdAsync(int id) =>
        await _ctx.Books.Include(b => b.Category).FirstOrDefaultAsync(b => b.Id == id);

    public async Task AddAsync(Book book) =>
        await _ctx.Books.AddAsync(book);

    public async Task SaveChangesAsync() =>
        await _ctx.SaveChangesAsync();
}