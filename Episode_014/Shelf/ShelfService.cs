using Microsoft.EntityFrameworkCore;

namespace Shelf;

public sealed class ShelfService(IDbContextFactory<ShelfDbContext> factory)
{
    public Task<List<Book>> SearchAsync(string input,
        ReadingStatus status = ReadingStatus.All, BookSort sort = BookSort.Id) =>
        SearchAsync(new ShelfQuery(input, status, sort));

    public async Task<List<Book>> SearchAsync(ShelfQuery request) =>
        (await PageAsync(request, 1, int.MaxValue)).Items;

    public async Task<PagedResult> PageAsync(
        ShelfQuery request, int requested, int size = 2)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(size, 1);
        var (input, status, sort) = request;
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
        if (status == ReadingStatus.Read)
            query = query.Where(b => b.IsRead);
        else if (status == ReadingStatus.Unread)
            query = query.Where(b => !b.IsRead);
        int matches = await query.CountAsync();
        int pages = matches == 0 ? 0 : 1 + (matches - 1) / size;
        int number = Math.Clamp(requested, 1, Math.Max(1, pages));
        var ordered = sort switch
        {
            BookSort.Title => query.OrderBy(b => b.Title)
                .ThenBy(b => b.Id),
            BookSort.Author => query.OrderBy(b => b.Author)
                .ThenBy(b => b.Title).ThenBy(b => b.Id),
            BookSort.Newest => query.OrderByDescending(b => b.Id),
            _ => query.OrderBy(b => b.Id)
        };
        var items = await ordered
            .Skip((number - 1) * size)
            .Take(size)
            .Select(b => new Book(b.Id, b.Title, b.Author, b.IsRead))
            .ToListAsync();
        return new PagedResult(items, matches, number, pages);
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
