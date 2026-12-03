using Hobbies_ITFinalProject.Models;
using Microsoft.EntityFrameworkCore;

namespace Hobbies_ITFinalProject.Data;

public static class SeedData
{
    private const int Aneesh = 1;
    private const int Alex = 2;

    public static void Apply(ModelBuilder mb)
    {
        mb.Entity<Member>().HasData(
            new Member { Id = Aneesh, Name = "Aneesh" },
            new Member { Id = Alex, Name = "Alex" });

        mb.Entity<Developer>().HasData(
            new Developer { Id = 1, Name = "Dev", Country = "Country" });

        mb.Entity<Genre>().HasData(
            new Genre { Id = 1, Name = "RPG" },
            new Genre { Id = 2, Name = "Adventure" },
            new Genre { Id = 3, Name = "Metroidvania" },
            new Genre { Id = 4, Name = "Sandbox" },
            new Genre { Id = 5, Name = "Roguelike" },
            new Genre { Id = 6, Name = "Simulation" },
            new Genre { Id = 7, Name = "Action-Adventure" },
            new Genre { Id = 8, Name = "Puzzle" },
            new Genre { Id = 9, Name = "Action RPG" });

        mb.Entity<Game>().HasData(
            new Game
            {
                Id = 1,
                Title = "title",
                Slug = "link1",
                ReleaseYear = 2019,
                Summary = "sumamry",
                WhyWeLoveIt = "TODO",
                DeveloperId = 1,
                GenreId = 1,
                FeaturedByMemberId = Aneesh
            },
            new Game
            {
                Id = 2,
                Title = "title",
                Slug = "link2",
                ReleaseYear = 2019,
                Summary = "summary",
                WhyWeLoveIt = "TODO",
                DeveloperId = 2,
                GenreId = 2,
                FeaturedByMemberId = Aneesh
            },

            new Game
            {
                Id = 3,
                Title = "Final Fantasy XV",
                Slug = "Final-Fantasy-XV",
                ReleaseYear = 2016,
                Summary = "summary",
                WhyWeLoveIt = "Great story in line with the Final Fantasy series. Great world building, character design, and gameplay. The chapters are split up" +
                "well and each section of the game feels unique, important, and transitions well from the previous one. The graphics, environments, and places you find yourself in the game are also diverse and well designed for their time.",
                DeveloperId = 3,
                GenreId = 3,
                FeaturedByMemberId = Alex
            },
            new Game
            {
                Id = 4,
                Title = "Black Myth: Wukong",
                Slug = "Black-Myth-Wukong",
                ReleaseYear = 2024,
                Summary = "summary",
                WhyWeLoveIt = "TODO",
                DeveloperId = 4,
                GenreId = 4,
                FeaturedByMemberId = Alex
            });

        mb.Entity<Review>().HasData(
            new Review { Id = 1, GameId = 1, MemberId = Aneesh, Rating = 10, HoursPlayed = 120, Comment = "Placeholder" },
            new Review { Id = 2, GameId = 1, MemberId = Alex, Rating = 8, HoursPlayed = 45, Comment = "Placeholder"},
            new Review { Id = 3, GameId = 2, MemberId = Aneesh, Rating = 10, HoursPlayed = 25, Comment = "Placeholder"},
            new Review { Id = 4, GameId = 2, MemberId = Alex, Rating = 7, HoursPlayed = 10, Comment = "Placeholder"});
    }
}