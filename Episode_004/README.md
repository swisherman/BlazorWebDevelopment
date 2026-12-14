# Episode 004 — Forms and validation

Compare the rules in BookDraft.cs with the EditForm and AddBook handler in Home.razor.

## Run from this episode folder

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10), then run

```sh
cd Shelf
dotnet build
dotnet run --no-launch-profile -- --urls http://127.0.0.1:5198
```

Open [the app](http://127.0.0.1:5198/). Stop with Ctrl+C. Restart after editing source files.

## Try it

Submit empty fields. Then filter for Dune and add Beloved by Toni Morrison.

## Expected result

The empty submission leaves the shelf unchanged. The valid submission clears the filter and shows four books. A full reload restores the three seed entries.

[All episodes](../README.md)
