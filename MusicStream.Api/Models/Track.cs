using System.ComponentModel.DataAnnotations;

namespace MusicStream.Api.Models;

public class Track
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string JamendoId { get; set; } = null!;

    [Required, MaxLength(300)]
    public string Title { get; set; } = null!;

    [MaxLength(300)]
    public string Artist { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Genre { get; set; } = "Unknown";

    [MaxLength(500)]
    public string AudioUrl { get; set; } = string.Empty;

    [MaxLength(500)]
    public string CoverUrl { get; set; } = string.Empty;

    public int Duration { get; set; }
}
