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
    var shelf = services.GetRequiredService<ShelfService>();
    await shelf.ReloadAsync();
    return shelf;
}

try
{
    int id;
    await using (var first = Open())
    {
        await using var scope = first.CreateAsyncScope();
        var shelf = await Load(scope.ServiceProvider);
        Check(shelf.Books.Count == 3 && shelf.Find(3)?.Title == "Dune", "Migration seeds three books");
        Check(ReferenceEquals(shelf, scope.ServiceProvider.GetRequiredService<ShelfService>()), "Scoped instance shared");
        id = await shelf.AddAsync("Beloved", "T. Morrison");
        Check(id == 4, "Generated key");
        await shelf.ToggleAsync(id);
        await shelf.UpdateAsync(id, "Beloved", "Toni Morrison");
        Check(shelf.IsRead(id), "Editing preserves read status");
        await shelf.DeleteAsync(2);
        Check(shelf.FinishedCount == 1 && shelf.Books.Count == 3, "Counts after delete");
        Check(shelf.Find(999) is null, "Missing ID");
    }
    await using (var second = Open())
    {
        await using var scope = second.CreateAsyncScope();
        var shelf = await Load(scope.ServiceProvider);
        Check(shelf.Find(id)?.Author == "Toni Morrison", "Edited author survives reopening");
        Check(shelf.IsRead(id) && shelf.FinishedCount == 1, "Read status survives reopening");
        Check(shelf.Find(2) is null && shelf.Books.Count == 3, "No reseed on reopen");
        int duplicate = await shelf.AddAsync("Dune", "Frank Herbert");
        Check(duplicate > id && shelf.Find(3)?.Title == "Dune", "Duplicate title has distinct ID");
        await shelf.DeleteAsync(duplicate);
        await shelf.DeleteAsync(id);
        Check(shelf.FinishedCount == 0, "Deleting finished book updates count");
        foreach (var book in shelf.Books.ToArray()) await shelf.DeleteAsync(book.Id);
    }
    await using (var third = Open())
    {
        await using var scope = third.CreateAsyncScope();
        var shelf = await Load(scope.ServiceProvider);
        Check(shelf.Books.Count == 0, "Empty shelf stays empty after reopening");
        Check(await shelf.AddAsync("New", "Reader") > id, "Deleted keys are not reused");
    }
    Check(typeof(BookDetails).GetCustomAttributes(typeof(RouteAttribute), false)
        .Cast<RouteAttribute>().Any(a => a.Template == "/books/{Id:int}"), "Details route retained");
    Check(typeof(BookDetails).GetProperty("Id")?.PropertyType == typeof(int), "Integer route parameter");
}
finally
{
    foreach (var suffix in new[] { "", "-wal", "-shm", "-journal" }) File.Delete(file + suffix);
}
