using Microsoft.EntityFrameworkCore;
using TraSlöjd.Models;

namespace TraSlöjd.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Artwork> Artworks => Set<Artwork>();
}
