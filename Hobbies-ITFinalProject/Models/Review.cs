using System.ComponentModel.DataAnnotations;

namespace Hobbies_ITFinalProject.Models;

public class Review
{
    public int Id { get; set; }

    [Range(1, 10)]
    public int Rating { get; set; }

    [Display(Name = "Hours Played"), Range(0, 10000)]
    public int HoursPlayed { get; set; }

    [StringLength(1000)]
    public string? Comment { get; set; }

    [Display(Name = "Game")]
    public int GameId { get; set; }
    public Game? Game { get; set; }

    [Display(Name = "Reviewer")]
    public int MemberId { get; set; }
    public Member? Member { get; set; }
}