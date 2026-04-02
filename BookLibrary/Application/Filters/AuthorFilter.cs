using BookLibrary.Application.Interfaces;
using BookLibrary.Domain;
using Microsoft.EntityFrameworkCore;

namespace BookLibrary.Application.Filters;

public class AuthorFilter : IBookFilter
{
    private readonly string _author;

    public AuthorFilter(string author)
    {
        _author = author;
    }

    public async Task<IEnumerable<Book>> ApplyAsync(IQueryable<Book> query)
    {
        return await query
            .Where(b => b.Author.Contains(_author))
            .ToListAsync();
    }
}