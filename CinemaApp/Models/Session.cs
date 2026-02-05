using SQLite;

namespace CinemaApp.Models;

[Table("Session")]
public class Session
{
    [PrimaryKey, AutoIncrement]
    public int IdSession { get; set; }

    [NotNull]
    public int IdMovie { get; set; }

    [NotNull]
    public string DataSession { get; set; } = string.Empty;

    [NotNull]
    public string Start { get; set; } = string.Empty;

    [NotNull]
    public string Final { get; set; } = string.Empty;

    public int Hall { get; set; } = 1;

    // Навигационное свойство
    [Ignore]
    public Movie? Movie { get; set; }
}