using SQLite;

namespace CinemaApp.Models;

[Table("Movie")]
public class Movie
{
    [PrimaryKey, AutoIncrement]
    public int IdMovie { get; set; }

    [NotNull]
    public string MovieTitle { get; set; } = string.Empty;

    [NotNull]
    public string MovieDescription { get; set; } = string.Empty;
}