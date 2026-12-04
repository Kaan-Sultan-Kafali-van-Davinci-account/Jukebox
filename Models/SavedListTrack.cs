namespace MvcMovie.Models;

public class SavesListTrack
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public int BPM { get; set; }
    public char Key { get; set; }
    public Collection? collection { get; set; }
}