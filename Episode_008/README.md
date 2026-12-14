# Episode 008 — Dependency injection and shared state

Use the .NET 10 SDK. From Episode_008 run

```powershell
dotnet build Shelf/Shelf.csproj -c Release
dotnet run --project Checks/Checks.csproj -c Release
dotnet run --project Shelf/Shelf.csproj --no-launch-profile -- --urls http://127.0.0.1:5198
```

Open http://127.0.0.1:5198/ and stop the server with Ctrl+C. The console checks exercise the service in two DI scopes. Check the actual routing separately in the browser.

## Try it
1. Add Beloved by Toni Morrison and mark it read. Search for Dune. Only one card appears.
2. Click Reading summary in the same tab. Expect Finished 1 of 4.
3. Click Back to shelf. Expect four cards, an empty search and Beloved still marked read.
4. Reload. Expect Finished 0 of 3. In this demo the collection lives only in the circuit.
5. Exercise: show the remaining count on Summary using Books.Count minus FinishedCount.

Read Program.cs for registration, App.razor for global interactivity and ShelfService.cs for the collection. Home retains the editor, delete confirmation and search text.

[All episodes](../README.md)
