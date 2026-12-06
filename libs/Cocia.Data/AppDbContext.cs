using Cocia.Domain.Institutions;
using Microsoft.EntityFrameworkCore;

namespace Cocia.Data;

public sealed class AppDbContext(DbContextOptions options): DbContext(options)
{
    public DbSet<Institution> Institutions => Set<Institution>();
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Institution>(builder =>
        {
            builder.Property(e => e.Name).HasMaxLength(200);
            builder.Property(i => i.Country).HasMaxLength(2).IsFixedLength();
            builder.HasIndex(i => new { i.Name, i.Country }).IsUnique();
        });
    }
}
