using BookLibrary.Domain;
using Microsoft.EntityFrameworkCore;

namespace BookLibrary.Infrastructure.Data;

public class LibraryDbContext : DbContext
{
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Category> Categories => Set<Category>();

    public LibraryDbContext(DbContextOptions<LibraryDbContext> options)
        : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>().HasData(
            new Category("Mystery") { Id = 1 },
            new Category("Horror") { Id = 2 },
            new Category("Sci-Fi") { Id = 3 },
            new Category("Documentary") { Id = 4 }
        );

        modelBuilder.Entity<Book>().HasData(
            new Book("The Hound of the Baskervilles", "Arthur Conan Doyle", 30, 1) { Id = 1 },
            new Book("Gone Girl", "Gillian Flynn", 40, 1) { Id = 2 },
            new Book("The Girl with the Dragon Tattoo", "Stieg Larsson", 35, 1) { Id = 3 },
            new Book("Murder on the Orient Express", "Agatha Christie", 28, 1) { Id = 4 },
            new Book("In the Woods", "Tana French", 32, 1) { Id = 5 },

            new Book("It", "Stephen King", 50, 2) { Id = 6 },
            new Book("The Shining", "Stephen King", 45, 2) { Id = 7 },
            new Book("Bird Box", "Josh Malerman", 33, 2) { Id = 8 },
            new Book("The Exorcist", "William Peter Blatty", 38, 2) { Id = 9 },
            new Book("Dracula", "Bram Stoker", 25, 2) { Id = 10 },

            new Book("Dune", "Frank Herbert", 55, 3) { Id = 11 },
            new Book("Neuromancer", "William Gibson", 42, 3) { Id = 12 },
            new Book("Foundation", "Isaac Asimov", 37, 3) { Id = 13 },
            new Book("Ender's Game", "Orson Scott Card", 30, 3) { Id = 14 },
            new Book("Snow Crash", "Neal Stephenson", 48, 3) { Id = 15 },

            new Book("Sapiens", "Yuval Noah Harari", 60, 4) { Id = 16 },
            new Book("Educated", "Tara Westover", 35, 4) { Id = 17 },
            new Book("The Immortal Life of Henrietta Lacks", "Rebecca Skloot", 40, 4) { Id = 18 },
            new Book("Into Thin Air", "Jon Krakauer", 28, 4) { Id = 19 },
            new Book("The Wright Brothers", "David McCullough", 33, 4) { Id = 20 }
        );
    }
}