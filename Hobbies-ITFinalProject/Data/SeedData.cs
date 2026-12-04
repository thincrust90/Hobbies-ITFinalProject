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
            new Developer { Id = 1, Name = "Naughty Dog", Country = "USA" },
            new Developer { Id = 2, Name = "AdHoc Studio", Country = "USA" },
            new Developer { Id = 3, Name = "Square Enix", Country = "Japan" },
            new Developer { Id = 4, Name = "Game Science", Country = "China" }
            );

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
                Title = "Uncharted 4",
                Slug = "uncharted-4",
                ReleaseYear = 2016,
                Summary = "Nathan Drake's fourth adventure.",
                WhyWeLoveIt = "It's amazing, great visuals, ahead of its time. The story is engaging and the characters are well-developed. The gameplay is also very satisfying. Everything about it is just fantastic.",
                ImageFileName = "unchartedFour.jpg",
                DeveloperId = 1,
                GenreId = 7,
                FeaturedByMemberId = Aneesh
            },
            new Game
            {
                Id = 2,
                Title = "Dispatch",
                Slug = "dispatch",
                ReleaseYear = 2025,
                Summary = "2D style art game, inspired by telltale's story-based create-your-own-adventure format. The game is based in the near future, where the protagonist is a retired superhero who retires and now works for a dispatch network of superheros.",
                WhyWeLoveIt = "Amazing.",
                ImageFileName = "dispatch.png",
                DeveloperId = 2,
                GenreId = 2,
                FeaturedByMemberId = Aneesh
            },

            new Game
            {
                Id = 3,
                Title = "Final Fantasy XV",
                Slug = "final-fantasy-xv",
                ReleaseYear = 2016,
                Summary = "Platforms include: PlayStation 4, Xbox One and newer models. PC. ",
                WhyWeLoveIt = "Great story in line with the Final Fantasy series. Great world building, character design, and gameplay. The chapters are split up" +
                "well and each section of the game feels unique, important, and transitions well from the previous one. The graphics, environments, and places you find yourself in the game are also diverse and well designed for their time.",
                ImageFileName = "finalFantasyXV.jpg",
                DeveloperId = 3,
                GenreId = 3,
                FeaturedByMemberId = Alex
            },
            new Game
            {
                Id = 4,
                Title = "Black Myth: Wukong",
                Slug = "Black-myth-wukong",
                ReleaseYear = 2024,
                Summary = "Platforms include: PlayStation 4, Xbox One and newer models. PC. ",
                WhyWeLoveIt = "Nice relaxed game with beautiful visuals. Great attention and effort put into the world design and Chinese mythology. Plenty of lore and information to read about in the game. Not a super hard game that gives a easy playthrough allowing the game to focus on storytelling and visuals. ",
                ImageFileName = "black-myth-wukong-cover.png",
                DeveloperId = 4,
                GenreId = 9,
                FeaturedByMemberId = Alex
            });

        mb.Entity<Review>().HasData(
            new Review { Id = 1, GameId = 1, MemberId = Aneesh, Rating = 10, HoursPlayed = 120, Comment = "Amazing visual storytelling and narrative." },
            new Review { Id = 2, GameId = 3, MemberId = Alex, Rating = 8, HoursPlayed = 45, Comment = "Fantastic world building and expansion within the Final Fantasy franchise."},
            new Review { Id = 3, GameId = 2, MemberId = Aneesh, Rating = 10, HoursPlayed = 25, Comment = "Great storytelling, would play again & again."},
            new Review { Id = 4, GameId = 4, MemberId = Alex, Rating = 8, HoursPlayed = 10, Comment = "Great visuals and focus on culture!"});
    }
}