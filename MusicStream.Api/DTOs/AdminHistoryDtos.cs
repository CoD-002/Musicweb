using System.ComponentModel.DataAnnotations;

namespace MusicStream.Api.DTOs;

public class AddHistoryDto
{
    [Required]
    [Range(1, int.MaxValue)]
    public int TrackId { get; set; }

    public bool IsFullPlay { get; set; }
}

public class ListenHistoryDto
{
    public int Id { get; set; }
    public TrackDto Track { get; set; } = null!;
    public DateTime ListenedAt { get; set; }
    public bool IsFullPlay { get; set; }
}

public class BlockUserDto
{
    [Required]
    public bool IsBlocked { get; set; }
}

public class AdminUserDto
{
    public int Id { get; set; }
    public string UserName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Role { get; set; } = null!;
    public bool IsBlocked { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class AdminStatsDto
{
    public int Users { get; set; }
    public int TracksCached { get; set; }
    public int Playlists { get; set; }
    public int Likes { get; set; }
    public int Listens { get; set; }
    public int FullPlays { get; set; }
    public int ExternalApiRequests { get; set; }
    public int CacheHits { get; set; }
}
