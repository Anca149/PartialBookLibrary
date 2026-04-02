using BookLibrary.Application.Filters;
using BookLibrary.Application.Interfaces;
using BookLibrary.Application.Services;
using BookLibrary.Infrastructure.Data;
using BookLibrary.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();

var connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=BookLibraryDB;Trusted_Connection=True;";

services.AddDbContext<LibraryDbContext>(options =>
    options.UseSqlServer(connectionString));

services.AddScoped<IBookRepository, BookRepository>();
services.AddScoped<ICategoryRepository, CategoryRepository>();
services.AddScoped<IBookService, BookService>();

var provider = services.BuildServiceProvider();
var bookService = provider.GetRequiredService<IBookService>();

while (true)
{
    Console.WriteLine("\n=== BOOK LIBRARY ===");
    Console.WriteLine("1. List all books");
    Console.WriteLine("2. Add book");
    Console.WriteLine("3. Borrow book");
    Console.WriteLine("4. Show return dates for user");
    Console.WriteLine("5. Filter books");
    Console.WriteLine("6. Order by title");
    Console.WriteLine("7. Group by category");
    Console.WriteLine("0. Exit");
    Console.Write("Choose: ");
    var choice = Console.ReadLine();

    try
    {
        switch (choice)
        {
            case "1":
                {
                    var books = await bookService.GetAllAsync();
                    foreach (var b in books)
                    {
                        var status = b.IsBorrowed
                            ? $"Borrowed by {b.BorrowerName}, due {b.DueDate:dd.MM.yyyy}"
                            : "Available";
                        Console.WriteLine($"{b.Id}. {b.Title} - {b.Author} [{b.Category.Name}] {b.Price} ({status})");
                    }
                    break;
                }
            case "2":
                {
                    Console.Write("Title: ");
                    var title = Console.ReadLine() ?? string.Empty;
                    Console.Write("Author: ");
                    var author = Console.ReadLine() ?? string.Empty;
                    Console.Write("Price: ");
                    decimal.TryParse(Console.ReadLine(), out var price);
                    Console.Write("CategoryId (1-Mystery, 2-Horror, 3-Sci-Fi, 4-Documentary): ");
                    int.TryParse(Console.ReadLine(), out var categoryId);

                    await bookService.AddBookAsync(title, author, price, categoryId);
                    Console.WriteLine("Book added.");
                    break;
                }
            case "3":
                {
                    Console.Write("Book Id: ");
                    int.TryParse(Console.ReadLine(), out var id);

                    var allBooks = await bookService.GetAllAsync();
                    var book = allBooks.FirstOrDefault(b => b.Id == id);

                    if (book == null)
                    {
                        Console.WriteLine("Book not found.");
                        break;
                    }

                    if (book.IsBorrowed)
                    {
                        Console.WriteLine("Book not available.");
                        break;
                    }

                    Console.Write("User name: ");
                    var userName = Console.ReadLine() ?? string.Empty;

                    try
                    {
                        await bookService.BorrowBookAsync(id, userName);
                        Console.WriteLine("Book borrowed.");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }

                    break;
                }
            case "4":
                {
                    Console.Write("User name: ");
                    var userName = Console.ReadLine() ?? string.Empty;
                    var books = await bookService.GetBorrowedByUserAsync(userName);
                    if (!books.Any())
                    {
                        Console.WriteLine("No borrowed books for this user.");
                        break;
                    }

                    foreach (var b in books)
                        Console.WriteLine($"{b.Title} - due {b.DueDate:dd.MM.yyyy}");
                    break;
                }
             case "5":
                {
                    Console.WriteLine("1. Filter by name");
                    Console.WriteLine("2. Filter by price");
                    Console.WriteLine("3. Filter by author");
                    Console.Write("Choose: ");
                    var f = Console.ReadLine();

                    if (f == "1")
                    {
                        Console.Write("Name contains: ");
                        var name = Console.ReadLine() ?? string.Empty;

                        var filter = new NameFilter(name);
                        var books = await bookService.ApplyFilterAsync(filter);

                        if (!books.Any())
                        {
                            Console.WriteLine("No books found.");
                            break;
                        }

                        foreach (var b in books)
                            Console.WriteLine($"{b.Id}. {b.Title} - {b.Author} [{b.Category.Name}] {b.Price}");
                    }
                    else if (f == "2")
                    {
                        Console.Write("Min price: ");
                        decimal.TryParse(Console.ReadLine(), out var min);
                        Console.Write("Max price: ");
                        decimal.TryParse(Console.ReadLine(), out var max);

                        var filter = new PriceFilter(min, max);
                        var books = await bookService.ApplyFilterAsync(filter);

                        if (!books.Any())
                        {
                            Console.WriteLine("No books found.");
                            break;
                        }

                        foreach (var b in books)
                            Console.WriteLine($"{b.Id}. {b.Title} - {b.Author} [{b.Category.Name}] {b.Price}");
                    }
                    else if (f == "3")
                    {
                        Console.Write("Author contains: ");
                        var author = Console.ReadLine() ?? string.Empty;

                        var filter = new AuthorFilter(author);
                        var books = await bookService.ApplyFilterAsync(filter);

                        if (!books.Any())
                        {
                            Console.WriteLine("No books found.");
                            break;
                        }

                        foreach (var b in books)
                            Console.WriteLine($"{b.Id}. {b.Title} - {b.Author} [{b.Category.Name}] {b.Price}");
                    }

                    break;
                }
            case "6":
                {
                    Console.Write("Ascending? (y/n): ");
                    var asc = Console.ReadLine()?.ToLower() == "y";
                    var books = await bookService.OrderByTitleAsync(asc);
                    foreach (var b in books)
                        Console.WriteLine($"{b.Id}. {b.Title} - {b.Author}");
                    break;
                }
            case "7":
                {
                    var groups = await bookService.GroupByCategoryAsync();
                    foreach (var g in groups)
                    {
                        Console.WriteLine($"\nCategory: {g.Key}");
                        foreach (var b in g)
                            Console.WriteLine($"  {b.Id}. {b.Title} - {b.Author}");
                    }
                    break;
                }
            case "0":
                return;
            default:
                Console.WriteLine("Invalid option.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}