using Microsoft.EntityFrameworkCore;

namespace Shelf;

public sealed class ShelfService(IDbContextFactory<ShelfDbContext> factory)
{
    public async Task<List<Book>> SearchAsync(string input)
    {
        await using var db = await factory.CreateDbContextAsync();
        var term = input.Trim();
        var query = db.Books.AsNoTracking();
        if (term.Length > 0)
        {
            var pattern = MakePattern(term);
            query = query.Where(b =>
                EF.Functions.Like(b.Title, pattern, "~") ||
                EF.Functions.Like(b.Author, pattern, "~"));
        }
        return await query.OrderBy(b => b.Id)
            .Select(b => new Book(b.Id, b.Title, b.Author, b.IsRead))
            .ToListAsync();
    }

    private static string MakePattern(string term)
    {
        var literal = term.Replace("~", "~~")
            .Replace("%", "~%").Replace("_", "~_");
        return "%" + literal + "%";
    }

    public async Task<Book?> FindAsync(int id)
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.Books.AsNoTracking()
            .Where(b => b.Id == id)
            .Select(b => new Book(b.Id, b.Title, b.Author, b.IsRead))
            .SingleOrDefaultAsync();
    }

    public async Task<(int Total, int Finished)> CountsAsync()
    {
        await using var db = await factory.CreateDbContextAsync();
        return (await db.Books.CountAsync(),
            await db.Books.CountAsync(b => b.IsRead));
    }

    public async Task<List<Book>> OtherBooksAsync(int id)
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.Books.AsNoTracking().Where(b => b.Id != id)
            .OrderBy(b => b.Id).Select(b => new Book(b.Id, b.Title, b.Author, b.IsRead))
            .ToListAsync();
    }

    public async Task<int> AddAsync(string title, string author)
    {
        await using var db = await factory.CreateDbContextAsync();
        var row = new BookEntity { Title = title, Author = author };
        db.Books.Add(row);
        await db.SaveChangesAsync();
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
    }
}
