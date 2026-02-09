using Microsoft.EntityFrameworkCore;
using MSM.Infrastructure.Persistence.Entities;

namespace MSM.Infrastructure.Persistence;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    
    public DbSet<RollEntity> Rolls { get; set; }
    

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RollEntity>()
            .Property(metricEntity => metricEntity.DateAdded)
            .HasColumnType("timestamp with time zone");
    }
}