# Episode 001 — Your first Blazor page

Trace the root route through App.razor and Routes.razor to Home.razor. Compare the browser tab, heading and paragraph.

## Run from this episode folder

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10), then run

```sh
cd Shelf
dotnet build
dotnet run --no-launch-profile -- --urls http://127.0.0.1:5198
```

Open [the app](http://127.0.0.1:5198/). Stop with Ctrl+C. Restart after editing source files.

## Try it

Change the title field in Home.razor from The Hobbit to Kindred.

## Expected result

After a restart and refresh, only the paragraph changes. The tab and heading still say Reading shelf.

[All episodes](../README.md)
