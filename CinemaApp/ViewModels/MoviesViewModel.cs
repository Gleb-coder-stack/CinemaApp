using System.Collections.ObjectModel;
using System.Windows.Input;
using CinemaApp.Models;
using CinemaApp.Services;

namespace CinemaApp.ViewModels;

public partial class MoviesViewModel : BaseViewModel
{
    private readonly DatabaseService _databaseService;
    private readonly IDialogService _dialogService;

    public ObservableCollection<Movie> Movies { get; } = new();

    public ICommand LoadMoviesCommand { get; }
    public ICommand AddMovieCommand { get; }
    public ICommand EditMovieCommand { get; }
    public ICommand DeleteMovieCommand { get; }

    public MoviesViewModel(DatabaseService databaseService, IDialogService dialogService)
    {
        _databaseService = databaseService;
        _dialogService = dialogService;

        LoadMoviesCommand = new Command(async () => await LoadMovies());
        AddMovieCommand = new Command(async () => await AddMovie());
        EditMovieCommand = new Command<Movie>(async (movie) => await EditMovie(movie));
        DeleteMovieCommand = new Command<Movie>(async (movie) => await DeleteMovie(movie));

        // Загружаем данные
        Task.Run(LoadMovies);
    }

    private async Task LoadMovies()
    {
        IsBusy = true;

        try
        {
            var movies = await _databaseService.GetMoviesAsync();
            Movies.Clear();
            foreach (var movie in movies)
            {
                Movies.Add(movie);
            }
        }
        catch (Exception ex)
        {
            await _dialogService.ShowAlertDialog("Ошибка", $"Не удалось загрузить фильмы: {ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task AddMovie()
    {
        string title = await Application.Current!.MainPage!.DisplayPromptAsync(
            "Добавить фильм",
            "Введите название фильма:",
            "Добавить",
            "Отмена",
            maxLength: 100);

        if (string.IsNullOrWhiteSpace(title))
            return;

        string description = await Application.Current.MainPage.DisplayPromptAsync(
            "Описание фильма",
            "Введите описание фильма:",
            "Сохранить",
            "Отмена",
            maxLength: 500,
            initialValue: "",
            keyboard: Keyboard.Text);

        if (string.IsNullOrWhiteSpace(description))
            return;

        var movie = new Movie
        {
            MovieTitle = title.Trim(),
            MovieDescription = description.Trim()
        };

        await _databaseService.SaveMovieAsync(movie);
        await LoadMovies();
    }

    private async Task EditMovie(Movie movie)
    {
        if (movie == null)
            return;

        string newTitle = await Application.Current!.MainPage!.DisplayPromptAsync(
            "Редактировать фильм",
            "Введите новое название фильма:",
            "Сохранить",
            "Отмена",
            maxLength: 100,
            initialValue: movie.MovieTitle);

        if (string.IsNullOrWhiteSpace(newTitle))
            return;

        string newDescription = await Application.Current.MainPage.DisplayPromptAsync(
            "Редактировать описание",
            "Введите новое описание фильма:",
            "Сохранить",
            "Отмена",
            maxLength: 500,
            initialValue: movie.MovieDescription,
            keyboard: Keyboard.Text);

        if (string.IsNullOrWhiteSpace(newDescription))
            return;

        var result = await _dialogService.ShowConfirmationDialog(
            "Подтверждение",
            $"Вы уверены, что хотите изменить фильм '{movie.MovieTitle}'?");

        if (!result)
            return;

        movie.MovieTitle = newTitle.Trim();
        movie.MovieDescription = newDescription.Trim();

        await _databaseService.SaveMovieAsync(movie);
        await LoadMovies();
    }

    private async Task DeleteMovie(Movie movie)
    {
        if (movie == null)
            return;

        var result = await _dialogService.ShowConfirmationDialog(
            "Подтверждение удаления",
            $"Вы уверены, что хотите удалить фильм '{movie.MovieTitle}'?",
            "Удалить",
            "Отмена");

        if (!result)
            return;

        await _databaseService.DeleteMovieAsync(movie);
        await LoadMovies();
        await _dialogService.ShowAlertDialog("Успешно", "Фильм удален");
    }
}