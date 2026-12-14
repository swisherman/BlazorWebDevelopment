# Episode 007 — Delete books with confirmation
Use the .NET 10 SDK. From Episode_007 run
```powershell
Set-Location Shelf
dotnet build
dotnet run --no-launch-profile -- --urls http://127.0.0.1:5198
```
Open http://127.0.0.1:5198/ and use Ctrl+C to stop.

## Check your work
1. Mark Dune read, add another Dune and filter by Dune. Expect IDs 3 and 4, finished 1 of 4.
2. Request deletion of ID 3 and cancel. Both remain. Confirm on the second attempt. Expect only ID 4 visible and 0 of 3 finished.
3. Edit ID 4, then confirm its deletion. The form returns to Add. Clear the search to see the other two books.
4. Add Beloved and check ID 5. Edit one book and delete a different one. The draft should survive.
5. Delete all books and compare the empty shelf message with a search that matches nothing. Reload to restore seed data.

The confirmation stays visible above the list when the filter changes. A valid save cancels a pending deletion. State lives in this page only.

[All episodes](../README.md)
