namespace BookLibrary.Domain;

public interface IBook
{
    int Id { get; }
    string Title { get; }
    string Author { get; }
    decimal Price { get; }
    bool IsBorrowed { get; }
    string? BorrowerName { get; }
    DateTime? DueDate { get; }
    int CategoryId { get; }
    Category Category { get; }
}