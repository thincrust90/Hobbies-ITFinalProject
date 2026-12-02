using System.ComponentModel.DataAnnotations;

namespace Hobbies_ITFinalProject.Models;

public class Developer
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = "";

    [StringLength(60)]
    public string? Country { get; set; }

    public ICollection<Game> Games { get; set; } = new List<Game>();
}