namespace BookLibrary.Domain;

public class Book : IBook
{
    public int Id { get; set; }
    public string Title { get; private set; }
    public string Author { get; private set; }
    public decimal Price { get; private set; }
    public bool IsBorrowed { get; private set; }
    public string? BorrowerName { get; private set; }
    public DateTime? DueDate { get; private set; }
    public int CategoryId { get; private set; }
    public Category Category { get; private set; }

    private Book() { }

    public Book(string title, string author, decimal price, int categoryId)
    {
        Title = title;
        Author = author;
        Price = price;
        CategoryId = categoryId;
    }

    public void Borrow(string userName)
    {
        if (IsBorrowed)
            throw new InvalidOperationException("Book not available.");

        IsBorrowed = true;
        BorrowerName = userName;
        DueDate = DateTime.Now.AddDays(14);
    }
}