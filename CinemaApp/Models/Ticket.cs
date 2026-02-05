using SQLite;

namespace CinemaApp.Models;

[Table("Tickets")]
public class Ticket
{
    [PrimaryKey, AutoIncrement]
    public int IdTicket { get; set; }

    [NotNull]
    public int IdSession { get; set; }

    [NotNull]
    public int IdMovie { get; set; }

    [NotNull]
    public string Category { get; set; } = "Стандарт";

    [NotNull]
    public decimal Price { get; set; }

    public string Sold { get; set; } = "Не продан";

    [NotNull]
    public int Place { get; set; }

    [NotNull]
    public int Row { get; set; }

    // Навигационные свойства
    [Ignore]
    public Session? Session { get; set; }

    [Ignore]
    public Movie? Movie { get; set; }
}