# Episode 003 — Live search

Inspect InteractiveServer, the input binding and Matches in Home.razor.

## Run from this episode folder

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10), then run

```sh
cd Shelf
dotnet build
dotnet run --no-launch-profile -- --urls http://127.0.0.1:5198
```

Open [the app](http://127.0.0.1:5198/). Stop with Ctrl+C. Restart after editing source files.

## Try it

Type DU, then xyz, then click Clear. Try searching for Herbert.

## Expected result

DU finds Dune, xyz finds nothing and Clear restores all three books. Herbert returns zero because the filter only inspects titles. Extend it to search authors too.

[All episodes](../README.md)
