using System.ComponentModel.DataAnnotations;

namespace MusicStream.Api.DTOs;

public class PlaylistCreateDto
{
    [Required(ErrorMessage = "Название обязательно")]
    [MaxLength(200, ErrorMessage = "Название не должно превышать 200 символов")]
    public string Name { get; set; } = null!;

    [MaxLength(1000)]
    public string? Description { get; set; }
}

public class AddTrackDto
{
    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Некорректный идентификатор трека")]
    public int TrackId { get; set; }
}

public class PlaylistDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public int TrackCount { get; set; }
}

public class PlaylistDetailDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<TrackDto> Tracks { get; set; } = new();
}
