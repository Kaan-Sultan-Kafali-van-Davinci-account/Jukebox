using Microsoft.AspNetCore.Mvc;
using MvcMovie.Models;

namespace MvcMovie.Controllers;

public class JukeboxController : Controller
{
    private static List<Collection> collections = new List<Collection>
    {
        new Collection { Id = 1, Name = "Pop" },
        new Collection { Id = 2, Name = "Rock" },
        new Collection { Id = 3, Name = "Hip-Hop" },
        new Collection { Id = 4, Name = "Jazz" },
        new Collection { Id = 5, Name = "Electronic" }
    };

    private static List<Track> tracks = new List<Track>
    {
        new Track { Id = 1, Title = "Pop Song A", BPM = 120, Key = "C", DurationSeconds = 180, CollectionId = 1 },
        new Track { Id = 2, Title = "Pop Song B", BPM = 100, Key = "Am", DurationSeconds = 200, CollectionId = 1 },
        new Track { Id = 3, Title = "Rock Song A", BPM = 140, Key = "E", DurationSeconds = 240, CollectionId = 2 },
        new Track { Id = 4, Title = "Jazz Song A", BPM = 90, Key = "F", DurationSeconds = 300, CollectionId = 4 }
    };

    public IActionResult Index()
    {
        return View(collections);
    }

    public IActionResult Songs(int id)
    {
        var collectionTracks = tracks.Where(s => s.CollectionId == id).ToList();
        ViewData["GenreName"] = collections.FirstOrDefault(g => g.Id == id)?.Name;
        return View(collectionTracks);
    }
}