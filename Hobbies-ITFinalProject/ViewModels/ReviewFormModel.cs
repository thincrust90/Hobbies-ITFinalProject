using System.ComponentModel.DataAnnotations;

namespace Hobbies_ITFinalProject.ViewModels;

public class ReviewFormViewModel
{
    public int Id { get; set; }

    [Required, StringLength(100), Display(Name = "Game")]
    public string GameTitle { get; set; } = "";

    [Required, StringLength(50), Display(Name = "Your name")]
    public string ReviewerName { get; set; } = "";

    [Range(1, 10)]
    public int Rating { get; set; } = 5;

    [Display(Name = "Hours Played"), Range(0, 10000)]
    public int HoursPlayed { get; set; }

    [StringLength(1000)]
    public string? Comment { get; set; }


    [StringLength(100), Display(Name = "Developer")]
    public string? DeveloperName { get; set; }

    [StringLength(50), Display(Name = "Genre")]
    public string? GenreName { get; set; }

    [Display(Name = "Release Year"), Range(1970, 2100)]
    public int? ReleaseYear { get; set; }

    [StringLength(300), Display(Name = "Short description")]
    public string? Summary { get; set; }
}
