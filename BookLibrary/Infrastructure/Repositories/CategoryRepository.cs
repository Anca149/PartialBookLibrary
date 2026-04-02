using BookLibrary.Application.Interfaces;
using BookLibrary.Domain;
using BookLibrary.Infrastructure.Data;

namespace BookLibrary.Infrastructure.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly LibraryDbContext _ctx;

    public CategoryRepository(LibraryDbContext ctx)
    {
        _ctx = ctx;
    }

    public IQueryable<Category> Query() => _ctx.Categories;
}