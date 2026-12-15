# Episode 013 — Pagination with EF Core

Use the .NET 10 SDK and a NuGet connection. From Episode_013 in PowerShell run

    dotnet run --project Checks/Checks.csproj
    dotnet run --project Shelf/Shelf.csproj --no-launch-profile -- --Demo=true --urls http://127.0.0.1:5198

Open http://127.0.0.1:5198/ and use Ctrl+C to stop. Omit --Demo=true for the normal shelf. The demo uses Shelf/shelf-demo.db and adds nine examples to the three migration rows on first creation only. To repeat with fresh data, stop the app and move the demo file and its matching sidecars together to a backup folder. Leave shelf.db alone.

## Try it

1. On a fresh demo choose Morrison, Unread and Title. Apply. Check Jazz and Song of Solomon on page one, Sula on page two. The shelf shows 1 finished out of 12.
2. Reset, sort by Title and Apply. Dune IDs 3 and 4 straddle the first two pages. The first page disables Previous. The sixth disables Next.
3. Reapply Morrison, Unread and Title. On page two delete Sula from the demo. Expect page one, two matches, both controls disabled and 1 finished out of 11.
4. Search for zzzz. Expect no matches, no page label and disabled buttons. Reset restores the view without undoing the deletion.

See PagedResult.cs for navigation flags, ShelfService.cs for counting and slicing, and Home.razor for Apply and refresh. The existing SearchAsync helper still returns all matches for the earlier checks. The UI uses PageAsync. The sample assumes a single reader. Concurrent writes can shift offset boundaries.

[All episodes](../README.md)
