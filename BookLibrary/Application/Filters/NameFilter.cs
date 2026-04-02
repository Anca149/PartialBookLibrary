using BookLibrary.Application.Interfaces;
using BookLibrary.Domain;
using Microsoft.EntityFrameworkCore;

namespace BookLibrary.Application.Filters;

public class NameFilter : IBookFilter
{
    private readonly string _name;

    public NameFilter(string name)
    {
        _name = name;
    }

    public async Task<IEnumerable<Book>> ApplyAsync(IQueryable<Book> query)
    {
        return await query
            .Where(b => b.Title.Contains(_name))
            .ToListAsync();
    }
}