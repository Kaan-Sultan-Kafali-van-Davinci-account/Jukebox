namespace MvcMovie.Models;

public class Track
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public int BPM { get; set; }
    public string? Key { get; set; }
    public int DurationSeconds { get; set; }
    public int CollectionId { get; set; }
}