using Microsoft.EntityFrameworkCore;
using MvcMovie.Models;

namespace MvcMovie.Data;

public class JukeboxContext : DbContext
{
    public JukeboxContext(DbContextOptions<JukeboxContext> options) : base(options) { }

    public DbSet<Collection> Collection { get; set; }
}