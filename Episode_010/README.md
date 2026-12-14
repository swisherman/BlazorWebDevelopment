# Episode 010 — Save the reading shelf with EF Core and SQLite

This is a single-user local demonstration. All visits use the same database. Keep it on the loopback address. Start in Episode_010 with the .NET 10 SDK and NuGet access.

```powershell
dotnet restore Shelf/Shelf.csproj
dotnet run --project Checks/Checks.csproj -c Release
dotnet run --project Shelf/Shelf.csproj --no-launch-profile -- --urls http://127.0.0.1:5198
```

Visit http://127.0.0.1:5198/ and use Ctrl+C to stop. The SQLite provider is pinned in Shelf.csproj. Program.cs applies the included InitialShelf migration on startup to Shelf/shelf.db. This setup requires no separate database server or global EF tool. The migration inserts three seed books once. Database files stay out of source control and video production archives. Back up any data you care about separately.

## Repeat the Episode 009 experiment
1. Start with a fresh copy. Add Beloved by T. Morrison and note its actual details address. A fresh database gives it ID 4.
2. Change the author to Toni Morrison, mark it read and delete Kindred. Expect Finished 1 of 3.
3. Reload the details page. Stop and restart the same app with the last command. Reload again. Verify the title, author and read status. Visit /books/2 and expect Book not found. Check /summary.
4. Restart again and check that no duplicate books appear. For the optional empty test use a separate disposable copy without the original database. Delete every book and restart. The shelf stays empty.

## Implementation notes
ShelfService stores a small snapshot for display. Each read and write uses a short-lived context. The app refreshes after a save and on page entry. It does not synchronize multiple tabs in real time. The initial migration is handwritten with a frozen target model and snapshot. Do not rerun the initial migration manually. Automated checks use a separate temporary database, reopen it with fresh service providers and remove only the test files. The browser restart exercise remains a manual check.

[All episodes](../README.md)
