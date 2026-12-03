using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hobbies_ITFinalProject.Models;

public class Game
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Title { get; set; } = "";

    [Required, StringLength(100)]
    public string Slug { get; set; } = "";

    [Display(Name = "Release Year"), Range(1970, 2100)]
    public int ReleaseYear { get; set; }

    [Required, StringLength(300)]
    public string Summary { get; set; } = "";

    [Display(Name = "Why We Love It"), StringLength(2000)]
    public string? WhyWeLoveIt { get; set; }

    [StringLength(100)]
    public string? ImageFileName { get; set; }

    public int DeveloperId { get; set; }
    public Developer? Developer { get; set; }

    public int GenreId { get; set; }
    public Genre? Genre { get; set; }

    public string? GameLink { get; set; }

    [Display(Name = "Featured By")]
    public int? FeaturedByMemberId { get; set; }

    [ForeignKey(nameof(FeaturedByMemberId))]
    public Member? FeaturedBy { get; set; }

    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}