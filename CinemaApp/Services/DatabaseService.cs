using CinemaApp.Models;
using SQLite;

namespace CinemaApp.Services;

public class DatabaseService
{
    private SQLiteAsyncConnection? _database;

    public DatabaseService()
    {
        InitializeDatabase();
    }

    private async void InitializeDatabase()
    {
        if (_database != null)
            return;

        var databasePath = Path.Combine(FileSystem.AppDataDirectory, "Cinema2.db");

        // Проверяем, существует ли файл базы данных
        if (!File.Exists(databasePath))
        {
            // Если базы данных нет, создаем пустую
            _database = new SQLiteAsyncConnection(databasePath);
            await CreateTables();
        }
        else
        {
            _database = new SQLiteAsyncConnection(databasePath);
        }
    }

    private async Task CreateTables()
    {
        await _database!.CreateTableAsync<Movie>();
        await _database.CreateTableAsync<Session>();
        await _database.CreateTableAsync<Ticket>();
    }

    // Movie operations
    public async Task<List<Movie>> GetMoviesAsync()
    {
        return await _database!.Table<Movie>().ToListAsync();
    }

    public async Task<Movie?> GetMovieAsync(int id)
    {
        return await _database!.Table<Movie>().Where(m => m.IdMovie == id).FirstOrDefaultAsync();
    }

    public async Task<int> SaveMovieAsync(Movie movie)
    {
        if (movie.IdMovie != 0)
        {
            return await _database!.UpdateAsync(movie);
        }
        else
        {
            return await _database!.InsertAsync(movie);
        }
    }

    public async Task<int> DeleteMovieAsync(Movie movie)
    {
        return await _database!.DeleteAsync(movie);
    }

    // Session operations
    public async Task<List<Session>> GetSessionsAsync()
    {
        var sessions = await _database!.Table<Session>().ToListAsync();

        // Загружаем информацию о фильмах для каждого сеанса
        foreach (var session in sessions)
        {
            session.Movie = await GetMovieAsync(session.IdMovie);
        }

        return sessions;
    }

    public async Task<List<Session>> GetSessionsByMovieAsync(int movieId)
    {
        return await _database!.Table<Session>().Where(s => s.IdMovie == movieId).ToListAsync();
    }

    public async Task<int> SaveSessionAsync(Session session)
    {
        if (session.IdSession != 0)
        {
            return await _database!.UpdateAsync(session);
        }
        else
        {
            return await _database!.InsertAsync(session);
        }
    }

    public async Task<int> DeleteSessionAsync(Session session)
    {
        return await _database!.DeleteAsync(session);
    }

    // Ticket operations
    public async Task<List<Ticket>> GetTicketsAsync()
    {
        var tickets = await _database!.Table<Ticket>().ToListAsync();

        foreach (var ticket in tickets)
        {
            ticket.Session = await _database.Table<Session>().Where(s => s.IdSession == ticket.IdSession).FirstOrDefaultAsync();
            ticket.Movie = await GetMovieAsync(ticket.IdMovie);
        }

        return tickets;
    }

    public async Task<List<Ticket>> GetTicketsBySessionAsync(int sessionId)
    {
        var tickets = await _database!.Table<Ticket>().Where(t => t.IdSession == sessionId).ToListAsync();

        foreach (var ticket in tickets)
        {
            ticket.Session = await _database.Table<Session>().Where(s => s.IdSession == ticket.IdSession).FirstOrDefaultAsync();
            ticket.Movie = await GetMovieAsync(ticket.IdMovie);
        }

        return tickets;
    }

    public async Task<int> SaveTicketAsync(Ticket ticket)
    {
        if (ticket.IdTicket != 0)
        {
            return await _database!.UpdateAsync(ticket);
        }
        else
        {
            return await _database!.InsertAsync(ticket);
        }
    }

    public async Task<int> DeleteTicketAsync(Ticket ticket)
    {
        return await _database!.DeleteAsync(ticket);
    }

    public async Task<Ticket?> GetTicketAsync(int id)
    {
        var ticket = await _database!.Table<Ticket>().Where(t => t.IdTicket == id).FirstOrDefaultAsync();
        if (ticket != null)
        {
            ticket.Session = await _database.Table<Session>().Where(s => s.IdSession == ticket.IdSession).FirstOrDefaultAsync();
            ticket.Movie = await GetMovieAsync(ticket.IdMovie);
        }
        return ticket;
    }

    public async Task<int> GetSoldTicketsCountAsync(int sessionId)
    {
        return await _database!.Table<Ticket>().Where(t => t.IdSession == sessionId && t.Sold == "Продан").CountAsync();
    }
}