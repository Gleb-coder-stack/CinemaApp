using System.Collections.ObjectModel;
using System.Windows.Input;
using CinemaApp.Models;
using CinemaApp.Services;

namespace CinemaApp.ViewModels;

public class SessionsViewModel : BaseViewModel
{
    public ObservableCollection<Session> Sessions { get; } = new();

    public ICommand LoadSessionsCommand { get; }
    public ICommand AddSessionCommand { get; }
    public ICommand EditSessionCommand { get; }
    public ICommand DeleteSessionCommand { get; }

    // Только конструктор без параметров
    public SessionsViewModel()
    {
        LoadSessionsCommand = new Command(async () => await LoadSessions());
        AddSessionCommand = new Command(async () => await AddSession());
        EditSessionCommand = new Command<Session>(async (session) => await EditSession(session));
        DeleteSessionCommand = new Command<Session>(async (session) => await DeleteSession(session));

        Task.Run(LoadSessions);
    }

    private async Task LoadSessions()
    {
        IsBusy = true;
        try
        {
            var database = new DatabaseService();
            var sessions = await database.GetSessionsAsync();

            MainThread.BeginInvokeOnMainThread(() =>
            {
                Sessions.Clear();
                foreach (var session in sessions)
                {
                    Sessions.Add(session);
                }
            });
        }
        catch (Exception ex)
        {
            await Application.Current!.MainPage!.DisplayAlert("Ошибка",
                $"Не удалось загрузить сеансы: {ex.Message}", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task AddSession()
    {
        var database = new DatabaseService();
        var movies = await database.GetMoviesAsync();

        if (!movies.Any())
        {
            await Application.Current!.MainPage!.DisplayAlert("Ошибка",
                "Сначала добавьте фильмы", "OK");
            return;
        }

        var movieTitles = movies.Select(m => m.MovieTitle).ToArray();
        var selectedTitle = await Application.Current.MainPage.DisplayActionSheet(
            "Выберите фильм", "Отмена", null, movieTitles);

        if (selectedTitle == "Отмена" || string.IsNullOrEmpty(selectedTitle))
            return;

        var selectedMovie = movies.FirstOrDefault(m => m.MovieTitle == selectedTitle);
        if (selectedMovie == null) return;

        var date = await Application.Current.MainPage.DisplayPromptAsync(
            "Дата сеанса", "Введите дату (ДД.ММ.ГГГГ):", "Далее", "Отмена", "01.01.2024");
        if (string.IsNullOrWhiteSpace(date)) return;

        var startTime = await Application.Current.MainPage.DisplayPromptAsync(
            "Время начала", "Введите время (ЧЧ:ММ):", "Сохранить", "Отмена", "10:00");
        if (string.IsNullOrWhiteSpace(startTime)) return;

        var session = new Session
        {
            IdMovie = selectedMovie.IdMovie,
            DataSession = date.Trim(),
            Start = startTime.Trim(),
            Final = "12:00",
            Hall = 1
        };

        await database.SaveSessionAsync(session);
        await LoadSessions();
    }

    private async Task EditSession(Session session)
    {
        if (session == null) return;

        await Application.Current!.MainPage!.DisplayAlert("Информация",
            $"Сеанс: {session.Movie?.MovieTitle}\nДата: {session.DataSession}\nВремя: {session.Start}", "OK");
    }

    private async Task DeleteSession(Session session)
    {
        if (session == null) return;

        bool result = await Application.Current!.MainPage!.DisplayAlert(
            "Подтверждение удаления",
            $"Удалить сеанс фильма '{session.Movie?.MovieTitle}'?\nДата: {session.DataSession} {session.Start}",
            "Удалить", "Отмена");

        if (!result) return;

        var database = new DatabaseService();
        await database.DeleteSessionAsync(session);
        await LoadSessions();
        await Application.Current.MainPage.DisplayAlert("Успешно", "Сеанс удален", "OK");
    }
}