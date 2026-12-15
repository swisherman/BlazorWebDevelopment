using Microsoft.EntityFrameworkCore;
namespace Shelf;

public static class DemoShelf
{
    public static async Task AddExamplesAsync(ShelfDbContext db)
    {
        db.Books.AddRange(
            new BookEntity { Title = "Dune", Author = "Frank Herbert" },
            new BookEntity { Title = "Beloved", Author = "Toni Morrison", IsRead = true },
            new BookEntity { Title = "Sula", Author = "Toni Morrison" },
            new BookEntity { Title = "Jazz", Author = "Toni Morrison" },
            new BookEntity { Title = "Song of Solomon", Author = "Toni Morrison" },
            new BookEntity { Title = "Emma", Author = "Jane Austen" },
            new BookEntity { Title = "Persuasion", Author = "Jane Austen" },
            new BookEntity { Title = "Frankenstein", Author = "Mary Shelley" },
            new BookEntity { Title = "The Time Machine", Author = "H. G. Wells" });
        await db.SaveChangesAsync();
    }
}
