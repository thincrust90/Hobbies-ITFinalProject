using System.ComponentModel.DataAnnotations;

namespace Hobbies_ITFinalProject.Models;

public class Member
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string Name { get; set; } = "";

    public ICollection<Review> Reviews { get; set; } = new List<Review>();
    public ICollection<Game> FeaturedGames { get; set; } = new List<Game>();
}
