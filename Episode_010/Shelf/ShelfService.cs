using Microsoft.EntityFrameworkCore;

namespace Shelf;

public sealed class ShelfService(IDbContextFactory<ShelfDbContext> factory)
{
    public IReadOnlyList<Book> Books { get; private set; } = Array.Empty<Book>();
    public int FinishedCount => Books.Count(b => b.IsRead);
    public Book? Find(int id) => Books.FirstOrDefault(b => b.Id == id);
    public bool IsRead(int id) => Find(id)?.IsRead == true;

    public async Task ReloadAsync()
    {
        await using var db = await factory.CreateDbContextAsync();
        Books = await db.Books.AsNoTracking()
            .OrderBy(b => b.Id)
            .Select(b => new Book(b.Id, b.Title, b.Author, b.IsRead))
            .ToListAsync();
    }

    public async Task<int> AddAsync(string title, string author)
    {
        await using var db = await factory.CreateDbContextAsync();
        var row = new BookEntity { Title = title, Author = author };
        db.Books.Add(row);
        await db.SaveChangesAsync();
        await ReloadAsync();
        return row.Id;
    }

    public Task UpdateAsync(int id, string title, string author) =>
        ChangeAsync(id, (_, row) =>
        {
            row.Title = title;
            row.Author = author;
        });

    public Task ToggleAsync(int id) =>
        ChangeAsync(id, (_, row) => row.IsRead = !row.IsRead);

    public Task DeleteAsync(int id) =>
        ChangeAsync(id, (db, row) => db.Books.Remove(row));

    private async Task ChangeAsync(int id, Action<ShelfDbContext, BookEntity> change)
    {
        await using var db = await factory.CreateDbContextAsync();
        var row = await db.Books.FindAsync(id);
        if (row is not null)
        {
            change(db, row);
            await db.SaveChangesAsync();
        }
        await ReloadAsync();
    }
}
