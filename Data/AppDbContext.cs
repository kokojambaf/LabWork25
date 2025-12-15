using LabWork25.Models;
using Microsoft.EntityFrameworkCore;

namespace LabWork25.Data;

public class AppDbContext : DbContext
{
    public DbSet<Film> Films => Set<Film>();
    public DbSet<Hall> Halls => Set<Hall>();
    public DbSet<Session> Sessions => Set<Session>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(
                "Server=localhost;Database=ispp3414;Integrated Security=True;TrustServerCertificate=True;");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Film>()
            .ToTable("Film")
            .HasKey(f => f.FilmId);

        modelBuilder.Entity<Hall>()
            .ToTable("Hall")
            .HasKey(h => h.HallId);

        modelBuilder.Entity<Session>()
            .ToTable("Session")
            .HasKey(s => s.SessionId);
    }
}


