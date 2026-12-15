using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using Shelf;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

bool demo = builder.Configuration.GetValue<bool>("Demo");
var file = Path.Combine(builder.Environment.ContentRootPath,
    demo ? "shelf-demo.db" : "shelf.db");
bool firstDemo = demo && !File.Exists(file);
var connection = new SqliteConnectionStringBuilder { DataSource = file };
builder.Services.AddDbContextFactory<ShelfDbContext>(options =>
    options.UseSqlite(connection.ToString()));
builder.Services.AddScoped<ShelfService>();

var app = builder.Build();
await using (var scope = app.Services.CreateAsyncScope())
{
    var factory = scope.ServiceProvider
        .GetRequiredService<IDbContextFactory<ShelfDbContext>>();
    await using var db = await factory.CreateDbContextAsync();
    await db.Database.MigrateAsync();
    if (firstDemo) await DemoShelf.AddExamplesAsync(db);
}
app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();
app.Run();
