# Episode 002 — Reusable Razor components

Follow the Book record from Book.cs through the loop in Home.razor to the Item parameter in BookCard.razor.

## Run from this episode folder

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10), then run

```sh
cd Shelf
dotnet build
dotnet run --no-launch-profile -- --urls http://127.0.0.1:5198
```

Open [the app](http://127.0.0.1:5198/). Stop with Ctrl+C. Restart after editing source files.

## Try it

Move the author paragraph above the heading in BookCard.razor.

## Expected result

All three cards show the author above the title. Try adding a fourth book with a unique ID.

[All episodes](../README.md)
