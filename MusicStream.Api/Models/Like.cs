namespace MusicStream.Api.Models;

public class Like
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int TrackId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
