using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Components;
using Shelf;

void Check(bool ok, string name)
{
    if (!ok) throw new InvalidOperationException(name);
    Console.WriteLine($"[PASS] {name}");
}

var file = Path.Combine(Path.GetTempPath(), $"shelf-{Guid.NewGuid():N}.db");
var connection = new SqliteConnectionStringBuilder { DataSource = file, Pooling = false };
ServiceProvider Open() => new ServiceCollection()
    .AddDbContextFactory<ShelfDbContext>(o => o.UseSqlite(connection.ToString()))
    .AddScoped<ShelfService>().BuildServiceProvider(validateScopes: true);

async Task<ShelfService> Load(IServiceProvider services)
{
    var factory = services.GetRequiredService<IDbContextFactory<ShelfDbContext>>();
    await using var db = await factory.CreateDbContextAsync();
    await db.Database.MigrateAsync();
    return services.GetRequiredService<ShelfService>();
}

try
{
    int id;
    await using (var first = Open())
    {
        await using var scope = first.CreateAsyncScope();
        var shelf = await Load(scope.ServiceProvider);
        Check(await shelf.CountsAsync() == (3,0), "Normal shelf has three starter books");
        Check(ReferenceEquals(shelf, scope.ServiceProvider.GetRequiredService<ShelfService>()), "Scoped instance shared");
        id = await shelf.AddAsync("Beloved", "T. Morrison");
        Check(id == 4, "Generated key");
        await shelf.ToggleAsync(id);
        await shelf.UpdateAsync(id, "Beloved", "Toni Morrison");
        Check((await shelf.FindAsync(id))?.IsRead == true, "Editing preserves status");
        await shelf.DeleteAsync(2);
        Check(await shelf.CountsAsync() == (3,1), "Counts after deletion");
        Check(await shelf.FindAsync(999) is null, "Missing ID");
    }
    await using (var second = Open())
    {
        await using var scope = second.CreateAsyncScope();
        var shelf = await Load(scope.ServiceProvider);
        Check((await shelf.FindAsync(id))?.Author == "Toni Morrison", "Author survives restart");
        Check((await shelf.FindAsync(id))?.IsRead == true, "Status survives restart");
        Check(await shelf.FindAsync(2) is null, "Deleted ID stays missing");
        await shelf.DeleteAsync(id);
        Check(await shelf.CountsAsync() == (2,0), "Deleting finished book updates count");
        foreach (var b in await shelf.SearchAsync("")) await shelf.DeleteAsync(b.Id);
    }
    await using (var third = Open())
    {
        await using var scope = third.CreateAsyncScope();
        var shelf = await Load(scope.ServiceProvider);
        Check(await shelf.CountsAsync() == (0,0), "Empty shelf stays empty");
        Check(await shelf.AddAsync("The Hobbit", "J. R. R. Tolkien") > id, "IDs not reused");
        await shelf.AddAsync("Kindred", "Octavia Butler");
        int dune = await shelf.AddAsync("Dune", "Frank Herbert");
        var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<ShelfDbContext>>();
        await using var db = await factory.CreateDbContextAsync();
        await DemoShelf.AddExamplesAsync(db);
        Check((await shelf.SearchAsync("   ")).Count == 12, "Whitespace restores all twelve");
        var copies = await shelf.SearchAsync("  HeRbErT ");
        Check(copies.Count == 2 && copies[0].Id == dune && copies[1].Id > dune, "Mixed case author and stable IDs");
        Check((await shelf.SearchAsync("UNe")).Count == 2, "Partial title finds both copies");
        Check((await shelf.SearchAsync("Morrison")).Count == 4, "Four Morrison books");
        Check((await shelf.SearchAsync("zzzz")).Count == 0, "Zero matches");
        Check(await shelf.CountsAsync() == (12,1), "Global counts independent of search");
        Check((await shelf.FindAsync(dune))?.Title == "Dune", "Direct lookup outside search");
        Check((await shelf.OtherBooksAsync(dune)).All(b=>b.Id != dune), "Details links exclude current book");
        var unread = await shelf.SearchAsync("Morrison", ReadingStatus.Unread, BookSort.Title);
        Check(unread.Select(b => b.Title).SequenceEqual(new[] { "Jazz", "Song of Solomon", "Sula" }), "Unread Morrison in title order");
        Check((await shelf.SearchAsync("Morrison", ReadingStatus.Read)).Single().Title == "Beloved", "Read Morrison");
        Check((await shelf.SearchAsync("Herbert", ReadingStatus.Read)).Count == 0, "No read Herbert books");
        Check((await shelf.SearchAsync("", ReadingStatus.Unread)).Count == 11, "Status without text");
        var byTitle = await shelf.SearchAsync("", sort: BookSort.Title);
        Check(byTitle.Where(b => b.Title == "Dune").Select(b => b.Id).SequenceEqual(copies.Select(b => b.Id)), "Title ties by ID");
        var byAuthor = await shelf.SearchAsync("", sort: BookSort.Author);
        Check(byAuthor.Select(b => b.Id).SequenceEqual(byTitle.OrderBy(b => b.Author, StringComparer.Ordinal).ThenBy(b => b.Title, StringComparer.Ordinal).ThenBy(b => b.Id).Select(b => b.Id)), "Author then title then ID");
        Check((await shelf.SearchAsync("", sort: BookSort.Newest)).Select(b => b.Id).SequenceEqual(byTitle.Select(b => b.Id).OrderByDescending(i => i)), "Newest ID first");
        await shelf.ToggleAsync(unread[0].Id);
        Check((await shelf.SearchAsync("Morrison", ReadingStatus.Unread)).Count == 2 && await shelf.CountsAsync() == (12,2), "Toggle updates membership and totals");
        await shelf.ToggleAsync(unread[0].Id);
        Check((await shelf.SearchAsync("")).Count == 12 && await shelf.CountsAsync() == (12,1), "Reset view and restore status");
        var filter = new ShelfQuery("Morrison", ReadingStatus.Unread, BookSort.Title);
        var address = ShelfLocation.Parse(" Morrison ", "unread", "title", "2");
        const string suffix = "?q=Morrison&status=unread&sort=title&page=2";
        Check(address.Filter == filter && address.Number == 2, "Restore all four query values");
        Check(address.HomeUrl == "/" + suffix, "Local shelf link");
        Check(address.BookUrl(7) == "/books/7" + suffix, "Details carry the same filters");
        Check(address.BookUrl(999) == "/books/999" + suffix, "Missing ID keeps search fields");
        Check(ShelfLocation.Parse(null, null, null, null).HomeUrl == "/", "Defaults omit query string");
        Check(ShelfLocation.Parse(" ", "99", "bad", "xyz").HomeUrl == "/", "Invalid choices use defaults");
        Check(new[] { "-5", "0", "9999999999999" }.All(x => ShelfLocation.Parse(null,null,null,x).Number == 1), "Invalid page values");
        Check(ShelfLocation.Parse("A & B",null,null,null).HomeUrl == "/?q=A%20%26%20B", "Ampersand stays in one value");
        Check(ShelfLocation.Parse("C# + 50%", "READ","AUTHOR","1").HomeUrl == "/?q=C%23%20%2B%2050%25&status=read&sort=author", "Encode punctuation and normalize choices");
        Check(ShelfLocation.Parse("x&sort=title",null,null,null).HomeUrl == "/?q=x%26sort%3Dtitle", "Text cannot add a second field");
        var firstPage = await shelf.PageAsync(filter, 1);
        Check(firstPage.Matches == 3 && firstPage.Pages == 2 && firstPage.Items.Select(b => b.Title).SequenceEqual(new[] { "Jazz", "Song of Solomon" }), "Two rows from three matches");
        Check(!firstPage.HasPrevious && firstPage.HasNext, "First page controls");
        var lastPage = await shelf.PageAsync(filter, 2);
        Check(lastPage.Items.Single().Title == "Sula" && lastPage.HasPrevious && !lastPage.HasNext, "Last page controls and Sula");
        var empty = await shelf.PageAsync(new ShelfQuery("zzzz"), 9);
        Check(empty.Pages == 0 && empty.Items.Count == 0 && !empty.HasNext && !empty.HasPrevious, "No results and no navigation");
        Check((await shelf.PageAsync(filter, -2)).Number == 1, "Negative request clamps to first");
        var exact = await shelf.PageAsync(new ShelfQuery(), 99);
        Check(exact.Pages == 6 && exact.Number == 6 && exact.Items.Count == 2 && !exact.HasNext, "Exact multiple has no extra page");
        var herbert = new ShelfQuery("Herbert", Sort: BookSort.Title);
        Check((await shelf.PageAsync(herbert, 1, 1)).Items.Single().Id == dune &&
              (await shelf.PageAsync(herbert, 2, 1)).Items.Single().Id == copies[1].Id, "Dune copies split by ID");
        bool rejected = false;
        try { await shelf.PageAsync(filter, 1, 0); }
        catch (ArgumentOutOfRangeException) { rejected = true; }
        Check(rejected, "Reject zero page size");
        await shelf.DeleteAsync(lastPage.Items.Single().Id);
        var afterDelete = await shelf.PageAsync(filter, 2);
        Check(afterDelete.Number == 1 && afterDelete.Pages == 1 && afterDelete.Matches == 2 &&
              !afterDelete.HasNext && !afterDelete.HasPrevious && afterDelete.Items.SequenceEqual(firstPage.Items), "Delete last row returns to first page");
        Check(await shelf.CountsAsync() == (11,1), "Shelf totals after deleting Sula");
        var reopened = await shelf.PageAsync(address.Filter, address.Number);
        Check(reopened.Number == 1 && reopened.Matches == 2, "Old bookmark after deletion");
        int special = await shelf.AddAsync("100%_~", "100%_~");
        Check((await shelf.SearchAsync("%")).Single().Id == special, "Literal percent");
        Check((await shelf.SearchAsync("_")).Single().Id == special, "Literal underscore");
        Check((await shelf.SearchAsync("~")).Single().Id == special, "Literal escape and no duplicate result");
        Check((await shelf.SearchAsync("' OR 1=1 --")).Count == 0, "SQL-like text remains a search value");
    }
    Check(typeof(BookDetails).GetCustomAttributes(typeof(RouteAttribute), false)
        .Cast<RouteAttribute>().Any(a => a.Template == "/books/{Id:int}"), "Details route retained");
    Check(typeof(BookDetails).GetProperty("Id")?.PropertyType == typeof(int), "Integer route parameter");
}
finally
{
    foreach (var suffix in new[] { "", "-wal", "-shm", "-journal" }) File.Delete(file + suffix);
}
