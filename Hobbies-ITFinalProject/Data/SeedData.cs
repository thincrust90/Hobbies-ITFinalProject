using Hobbies_ITFinalProject.Models;
using Microsoft.EntityFrameworkCore;

namespace Hobbies_ITFinalProject.Data;

public static class SeedData
{
    public static void Apply(ModelBuilder mb)
    {
        mb.Entity<Member>().HasData(
            new Member { Id = 1, Name = "Aneesh" },
            new Member { Id = 2, Name = "Teammate" });

        mb.Entity<Developer>().HasData(
            new Developer { Id = 1, Name = "Studio A", Country = "Japan" });

        mb.Entity<Genre>().HasData(
            new Genre { Id = 1, Name = "RPG" });

        mb.Entity<Game>().HasData(
            new Game
            {
                Id = 1,
                Title = "Game One",
                Slug = "game-one",
                ReleaseYear = 2020,
                Summary = "One-sentence summary.",
                WhyWeLoveIt = "A paragraph about why.",
                ImageFileName = "game-one.jpg",
                DeveloperId = 1,
                GenreId = 1,
                FeaturedByMemberId = 1
            });

        mb.Entity<Review>().HasData(
            new Review { Id = 1, GameId = 1, MemberId = 1, Rating = 9, HoursPlayed = 60, Comment = "..." },
            new Review { Id = 2, GameId = 1, MemberId = 2, Rating = 7, HoursPlayed = 20, Comment = "..." });
    }
}