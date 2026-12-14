# Episode 006 — Edit a book
Install the .NET 10 SDK. From Episode_006 run
```powershell
Set-Location Shelf
dotnet build
dotnet run --no-launch-profile -- --urls http://127.0.0.1:5198
```
Open http://127.0.0.1:5198/ and stop with Ctrl+C.

## Try it
1. Mark Dune read. Expect 1 of 3. Filter by Dune.
2. Edit Dune. Blank the title and save. Expect a validation error. Cancel. The search remains, the book is unchanged and validation clears.
3. Rename Dune to Arrakis and save. The search clears, the book stays read and the count stays 1 of 3.
4. Change only its author. Save and add a second Arrakis. Expect 1 of 4. Only the edited copy is read.
5. Refresh to restore the seed books.

Home owns the selected ID and BookDraft. Edit replaces any unsaved Add draft. While editing, other Edit buttons are disabled. FindIndex assumes the selected book still exists in this in-memory list. For practice, add a warning before discarding a partially completed Add form.

[All episodes](../README.md)
