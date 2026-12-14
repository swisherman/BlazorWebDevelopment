# Episode 009 — Page navigation and route parameters

Install the .NET 10 SDK and run these commands from Episode_009.

```powershell
dotnet build Shelf/Shelf.csproj -c Release
dotnet run --project Checks/Checks.csproj -c Release
dotnet run --project Shelf/Shelf.csproj --no-launch-profile -- --urls http://127.0.0.1:5198
```

Open http://127.0.0.1:5198/ and stop the server with Ctrl+C. The twelve checks cover service behavior and route metadata. Test actual navigation separately.

## Browser exercises
1. Mark Dune read. Click its title in the same tab. Expect /books/3, Frank Herbert and Read.
2. Use the other-book links to open Kindred. Expect /books/2, Octavia Butler and Unread.
3. Enter /books/999. The page should show Book not found and a working Back to shelf link. /books/abc does not match the integer route.
4. Open Dune, follow Back to shelf and confirm its deletion. Use browser Back once. The deleted ID should be missing within this circuit.
5. Reload Home, add Beloved by Toni Morrison and click its title. Reload /books/4. The new circuit has only the seed records. IDs are local to this in-memory shelf.

For practice, add a link to /summary from both the success and missing states.

[All episodes](../README.md)
