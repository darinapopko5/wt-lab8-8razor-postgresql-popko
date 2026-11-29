using System.ComponentModel.DataAnnotations;
namespace MusicLibrary.Domain;
public class Artist
{
    public int Id { get; set; }
    [Required, StringLength(120)] public string Name { get; set; } = string.Empty;
    [StringLength(80)] public string Country { get; set; } = string.Empty;
    [StringLength(1000)] public string Biography { get; set; } = string.Empty;
}
