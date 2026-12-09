using System.ComponentModel.DataAnnotations;

namespace MusicStream.Api.Models;

public class Playlist
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Name { get; set; } = null!;

    [MaxLength(1000)]
    public string? Description { get; set; }

    public int UserId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<PlaylistTrack> Tracks { get; set; } = new();
}
