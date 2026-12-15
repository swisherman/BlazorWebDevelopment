# C# Blazor Web Application Development

Build a reading shelf with C# and .NET 10. Each episode is a complete, independent Blazor Web App. You can start at any lesson without running a separate API or setting up a database.

## Quick start

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10). From the repository root, run the following commands.

```sh
cd Episode_001/Shelf
dotnet build
dotnet run --no-launch-profile -- --urls http://127.0.0.1:5198
```

Open [the reading shelf](http://127.0.0.1:5198/). Press Ctrl+C to stop the server before starting another episode. Substitute the episode folder you want in the first command.

## Lessons

1. [Your first Blazor page](Episode_001/)
2. [Reusable Razor components](Episode_002/)
3. [Live search](Episode_003/)
4. [Forms and validation](Episode_004/)
5. [Child-to-parent events](Episode_005/)
6. [Editing Existing Books](Episode_006/)
7. [Deleting Books with Confirmation](Episode_007/)
8. [Dependency Injection and Shared State](Episode_008/)
9. [Page Navigation and Route Parameters](Episode_009/)
10. [Database Persistence with EF Core and SQLite](Episode_010/)
- [Episode 011 — Search by Title and Author with EF Core and SQLite](Episode_011/)
- [Episode 012 — Filter and Sort Books with EF Core and SQLite](Episode_012/)
- [Episode 013 — Pagination with EF Core, Skip and Take](Episode_013/)
- [Episode 014 — Bookmark Searches and Restore Navigation with Blazor Query Strings](Episode_014/)
