using BookLibrary.Application.Interfaces;
using BookLibrary.Domain;
using Microsoft.EntityFrameworkCore;

namespace BookLibrary.Application.Filters;

public class PriceFilter : IBookFilter
{
    private readonly decimal _min;
    private readonly decimal _max;

    public PriceFilter(decimal min, decimal max)
    {
        _min = min;
        _max = max;
    }

    public async Task<IEnumerable<Book>> ApplyAsync(IQueryable<Book> query)
    {
        return await query
            .Where(b => b.Price >= _min && b.Price <= _max)
            .ToListAsync();
    }
}