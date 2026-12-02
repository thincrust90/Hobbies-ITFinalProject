using System.ComponentModel.DataAnnotations;

namespace Hobbies_ITFinalProject.Models;

public class Genre
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string Name { get; set; } = "";

    public ICollection<Game> Games { get; set; } = new List<Game>();
}