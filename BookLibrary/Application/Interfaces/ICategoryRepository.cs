using BookLibrary.Domain;

namespace BookLibrary.Application.Interfaces;

public interface ICategoryRepository
{
    IQueryable<Category> Query();
}