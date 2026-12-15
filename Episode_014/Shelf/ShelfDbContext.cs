using Microsoft.EntityFrameworkCore;

namespace Shelf;

public sealed class ShelfDbContext(DbContextOptions<ShelfDbContext> options)
    : DbContext(options)
{
    public DbSet<BookEntity> Books => Set<BookEntity>();
}
