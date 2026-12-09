namespace MusicStream.Api.Models;

public class ListenHistory
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int TrackId { get; set; }
    public DateTime ListenedAt { get; set; } = DateTime.UtcNow;
    public bool IsFullPlay { get; set; }
}
