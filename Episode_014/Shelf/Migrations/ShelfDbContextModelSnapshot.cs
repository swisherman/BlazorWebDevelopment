using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Shelf.Migrations;

[DbContext(typeof(ShelfDbContext))]
public sealed class ShelfDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder) =>
        InitialShelfModel.Build(modelBuilder);
}
