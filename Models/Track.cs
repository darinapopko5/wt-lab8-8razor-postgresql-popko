using System.ComponentModel.DataAnnotations;
namespace MusicLibrary.Domain;
public class Track
{
    public int Id { get; set; }
    [Required, StringLength(160)] public string Title { get; set; } = string.Empty;
    [Range(1, 7200)] public int DurationSeconds { get; set; } = 180;
    [Required, StringLength(60)] public string Genre { get; set; } = string.Empty;
    [Range(1900, 2100)] public int ReleaseYear { get; set; } = 2024;
    [Range(1, int.MaxValue)] public int ArtistId { get; set; }
    [Range(1, int.MaxValue)] public int AlbumId { get; set; }
    public bool IsExplicit { get; set; }
    [Range(64, 1411)] public int BitrateKbps { get; set; } = 320;
    [StringLength(1200)] public string Description { get; set; } = string.Empty;
}
