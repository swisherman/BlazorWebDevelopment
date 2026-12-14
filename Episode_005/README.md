# Episode 005 — Child-to-parent events

Trace Changed in BookCard.razor to Toggle in Home.razor. The parent keeps a set of completed book IDs.

## Run from this episode folder

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10), then run

```sh
cd Shelf
dotnet build
dotnet run --no-launch-profile -- --urls http://127.0.0.1:5198
```

Open [the app](http://127.0.0.1:5198/). Stop with Ctrl+C. Restart after editing source files.

## Try it

Mark Dune read, search for Kindred, then clear the search.

## Expected result

The count stays at one of three and Dune offers Mark unread. A full reload resets the in-memory state.

[All episodes](../README.md)
