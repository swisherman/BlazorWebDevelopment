# Episode 014 — Bookmark a search and return from book details

Use the .NET 10 SDK and a NuGet connection. From Episode_014 in PowerShell run

    dotnet run --project Checks/Checks.csproj
    dotnet run --project Shelf/Shelf.csproj --no-launch-profile -- --Demo=true --urls http://127.0.0.1:5198

Open http://127.0.0.1:5198/ and use Ctrl+C to stop. Omit --Demo=true for the normal shelf. The demo uses Shelf/shelf-demo.db and adds nine examples to the three migration rows on first creation only. To repeat with fresh data, stop the app and move the demo file and its matching sidecars together to a backup folder. Leave shelf.db alone.

## Try it

[Open the demo search](http://127.0.0.1:5198/?q=Morrison&status=unread&sort=title&page=2)

    http://127.0.0.1:5198/?q=Morrison&status=unread&sort=title&page=2

1. Start a fresh demo and open that address locally. Expect Sula on page two. Refresh and paste the address into another tab. Use Previous and try browser Back and Forward.
2. Open Sula, follow another book and use Back to shelf. Check all four controls and page two. Repeat with /books/999 and the original query string to try the missing book branch.
3. Change page to two, -3 and 999. Expect the first, first and last available pages respectively. Apply A & B as the term. Check for %26 in the address and the original text after reload.
4. Save both the Morrison search and Sula details URLs. Delete Sula on the demo shelf. Reopen the old details link. Expect a missing book and a working return link to Jazz and Song of Solomon on page one. An old URL may still request page two. The displayed page is clamped to the available data.

ShelfLocation.cs builds local paths for this root-hosted project. Only applied search fields travel in the URL. Use sample data because query text is visible in history and copied links. Automated checks cover parsing, link construction and database behavior. Run the browser steps separately.
