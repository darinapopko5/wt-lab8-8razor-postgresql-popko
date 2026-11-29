using System.ComponentModel.DataAnnotations;
namespace MusicLibrary.Domain;
public class Album
{
    public int Id { get; set; }
    [Required, StringLength(160)] public string Title { get; set; } = string.Empty;
    [Range(1900, 2100)] public int ReleaseYear { get; set; } = 2024;
    [StringLength(60)] public string Genre { get; set; } = string.Empty;
    [Range(1, int.MaxValue)] public int ArtistId { get; set; }
}
