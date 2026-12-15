using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Shelf.Migrations;

[DbContext(typeof(ShelfDbContext))]
[Migration("20261214000001_InitialShelf")]
public sealed class InitialShelf : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Books",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Title = table.Column<string>(type: "TEXT", nullable: false),
                Author = table.Column<string>(type: "TEXT", nullable: false),
                IsRead = table.Column<bool>(type: "INTEGER", nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_Books", b => b.Id));

        migrationBuilder.Sql("""
            INSERT INTO Books (Title, Author, IsRead) VALUES
              ('The Hobbit', 'J. R. R. Tolkien', 0),
              ('Kindred', 'Octavia Butler', 0),
              ('Dune', 'Frank Herbert', 0);
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder) =>
        migrationBuilder.DropTable(name: "Books");

    protected override void BuildTargetModel(ModelBuilder modelBuilder) =>
        InitialShelfModel.Build(modelBuilder);
}

// Frozen migration model. Keep separate from the live DbContext.
internal static class InitialShelfModel
{
    internal static void Build(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "10.0.11");
        modelBuilder.Entity("Shelf.BookEntity", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
            b.Property<string>("Author").IsRequired().HasColumnType("TEXT");
            b.Property<bool>("IsRead").HasColumnType("INTEGER");
            b.Property<string>("Title").IsRequired().HasColumnType("TEXT");
            b.HasKey("Id");
            b.ToTable("Books");
        });
    }
}
