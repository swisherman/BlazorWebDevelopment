# Episode 011 — Search by title or author

Use the .NET 10 SDK and a NuGet connection. From Episode_011 in PowerShell run

    dotnet run --project Checks/Checks.csproj
    dotnet run --project Shelf/Shelf.csproj --no-launch-profile -- --Demo=true --urls http://127.0.0.1:5198

Open http://127.0.0.1:5198/ and use Ctrl+C to stop. Omit --Demo=true for the normal shelf. The demo uses Shelf/shelf-demo.db and adds nine examples to the three migration rows on first creation only. To repeat with fresh data, stop the app and move the demo file and its matching sidecars together to a backup folder. Leave shelf.db alone.

## Try it

1. Search for Morrison and expect four matches. Type Herbert without submitting. The label and results should still reflect Morrison.
2. Press Enter and expect Dune twice with different IDs. Toggle one copy and check that the total stays twelve. Open each details page to compare statuses.
3. Search for zzzz and then Clear. Expect zero and then twelve. Add a title containing % and search for that literal character.
4. Restart the demo and check your change persists. The Checks project uses a separate temporary database.

Read Home.razor for the two form handlers and ShelfService.cs for the LIKE pattern and counts. Default SQLite LIKE folds ASCII case. A leading wildcard can require scanning the table.

[All episodes](../README.md)
