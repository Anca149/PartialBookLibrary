namespace BookLibrary.Domain;

public class Category : ICategory
{
    public int Id { get; set; }
    public string Name { get; private set; }

    private Category() { }

    public Category(string name)
    {
        Name = name;
    }
}