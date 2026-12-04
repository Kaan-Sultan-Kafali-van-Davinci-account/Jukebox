using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MvcMovie.Models;

public class Collection
{
    [Key]
    [Column("Primary_Key")]
    public int Id { get; set; }

    [Column("Collection")]
    public string Name { get; set; } = "";
}