using Shelf;
using Microsoft.Extensions.DependencyInjection;

void Check(bool result, string message)
{
    if (!result) throw new InvalidOperationException(message);
    Console.WriteLine($"[PASS] {message}");
}

using var provider = new ServiceCollection().AddScoped<ShelfService>()
    .BuildServiceProvider(validateScopes: true);
using var first = provider.CreateScope();
var home = first.ServiceProvider.GetRequiredService<ShelfService>();
var summary = first.ServiceProvider.GetRequiredService<ShelfService>();
Check(ReferenceEquals(home, summary), "One instance in the same scope");
home.Add("Beloved", "Toni Morrison");
home.Toggle(4);
Check(summary.Books.Count == 4 && summary.FinishedCount == 1 && summary.IsRead(4),
    "Summary sees the added and finished book");
using var second = provider.CreateScope();
var fresh = second.ServiceProvider.GetRequiredService<ShelfService>();
Check(fresh.Books.Count == 3 && fresh.FinishedCount == 0, "Separate scope starts fresh");
home.Update(4, "Revised", "Toni Morrison");
Check(summary.Find(4)?.Title == "Revised" && summary.IsRead(4), "Edit preserves status");
home.Delete(4);
Check(summary.Find(4) is null && summary.FinishedCount == 0, "Delete clears status");
home.Add("Dune", "Frank Herbert");
Check(home.Find(5)?.Title == "Dune" && home.Find(3) is not null, "Unique IDs after deletion");
home.Toggle(3);
home.Toggle(3);
Check(summary.FinishedCount == 0, "Toggle twice restores count");
