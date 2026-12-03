using Hobbies_ITFinalProject.Models;
using Microsoft.EntityFrameworkCore;

namespace Hobbies_ITFinalProject.Data;

public class GameReviewContext : DbContext
{
    public GameReviewContext(DbContextOptions<GameReviewContext> options) : base(options) { }

    public DbSet<Member> Members => Set<Member>();
    public DbSet<Developer> Developers => Set<Developer>();
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<Game> Games => Set<Game>();
    public DbSet<Review> Reviews => Set<Review>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Game>().HasIndex(g => g.Slug).IsUnique();
        modelBuilder.Entity<Review>().HasIndex(r => new { r.GameId, r.MemberId }).IsUnique();

        modelBuilder.Entity<Game>().HasIndex(g => g.Title).IsUnique();
        modelBuilder.Entity<Member>().HasIndex(m => m.Name).IsUnique();
        modelBuilder.Entity<Developer>().HasIndex(d => d.Name).IsUnique();
        modelBuilder.Entity<Genre>().HasIndex(g => g.Name).IsUnique();

        SeedData.Apply(modelBuilder);
    }
}