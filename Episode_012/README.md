# Episode 012 — Filtering and sorting the reading shelf

Use the .NET 10 SDK and a NuGet connection. From Episode_011 in PowerShell run

    dotnet run --project Checks/Checks.csproj
    dotnet run --project Shelf/Shelf.csproj --no-launch-profile -- --Demo=true --urls http://127.0.0.1:5198

Open http://127.0.0.1:5198/ and use Ctrl+C to stop. Omit --Demo=true for the normal shelf. The demo uses Shelf/shelf-demo.db and adds nine examples to the three migration rows on first creation only. To repeat with fresh data, stop the app and move the demo file and its matching sidecars together to a backup folder. Leave shelf.db alone.

## Try it

1. Search for Morrison. Apply Unread and Title. Expect Jazz, Song of Solomon and Sula. Finished stays at 1 of 12.
2. Mark Jazz read. Two matches remain and Finished becomes 2 of 12. Apply Read to find Beloved and Jazz.
3. Apply Herbert, All and Title. Dune IDs 3 and 4 appear in that order. Edit the second author to F. Example. Only ID 3 still matches. Reset to see both copies.
4. Author sorts by the stored name, then title and ID. Newest uses descending ID. Reset restores all rows in ID order and preserves edits.

See ShelfQuery.cs for the applied choices, Home.razor for form state and ShelfService.cs for filtering before materialization. The Checks project uses a temporary database.

[All episodes](../README.md)
