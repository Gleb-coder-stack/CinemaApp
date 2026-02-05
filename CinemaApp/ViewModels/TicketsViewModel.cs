using System.Collections.ObjectModel;
using System.Windows.Input;
using CinemaApp.Models;
using CinemaApp.Services;

namespace CinemaApp.ViewModels;

public class TicketsViewModel : BaseViewModel
{
    public ObservableCollection<Ticket> Tickets { get; } = new();

    public ICommand LoadTicketsCommand { get; }
    public ICommand AddTicketCommand { get; }
    public ICommand EditTicketCommand { get; }
    public ICommand DeleteTicketCommand { get; }
    public ICommand SellTicketCommand { get; }

    // Только конструктор без параметров
    public TicketsViewModel()
    {
        LoadTicketsCommand = new Command(async () => await LoadTickets());
        AddTicketCommand = new Command(async () => await AddTicket());
        EditTicketCommand = new Command<Ticket>(async (ticket) => await EditTicket(ticket));
        DeleteTicketCommand = new Command<Ticket>(async (ticket) => await DeleteTicket(ticket));
        SellTicketCommand = new Command<Ticket>(async (ticket) => await SellTicket(ticket));

        Task.Run(LoadTickets);
    }

    private async Task LoadTickets()
    {
        IsBusy = true;
        try
        {
            var database = new DatabaseService();
            var tickets = await database.GetTicketsAsync();

            MainThread.BeginInvokeOnMainThread(() =>
            {
                Tickets.Clear();
                foreach (var ticket in tickets)
                {
                    Tickets.Add(ticket);
                }
            });
        }
        catch (Exception ex)
        {
            await Application.Current!.MainPage!.DisplayAlert("Ошибка",
                $"Не удалось загрузить билеты: {ex.Message}", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task AddTicket()
    {
        var database = new DatabaseService();
        var sessions = await database.GetSessionsAsync();

        if (!sessions.Any())
        {
            await Application.Current!.MainPage!.DisplayAlert("Ошибка",
                "Сначала добавьте сеансы", "OK");
            return;
        }

        var sessionOptions = sessions.Select(s =>
            $"{s.Movie?.MovieTitle} - {s.DataSession} {s.Start}").ToArray();
        var selectedOption = await Application.Current.MainPage.DisplayActionSheet(
            "Выберите сеанс", "Отмена", null, sessionOptions);

        if (selectedOption == "Отмена" || string.IsNullOrEmpty(selectedOption))
            return;

        var selectedSession = sessions.FirstOrDefault(s =>
            $"{s.Movie?.MovieTitle} - {s.DataSession} {s.Start}" == selectedOption);
        if (selectedSession == null) return;

        var categories = new[] { "Стандарт", "VIP", "Премиум" };
        var selectedCategory = await Application.Current.MainPage.DisplayActionSheet(
            "Выберите категорию", "Отмена", null, categories);

        if (selectedCategory == "Отмена" || string.IsNullOrEmpty(selectedCategory))
            return;

        var price = await Application.Current.MainPage.DisplayPromptAsync(
            "Цена", "Введите цену:", "Далее", "Отмена", "500");
        if (string.IsNullOrWhiteSpace(price)) return;

        if (!decimal.TryParse(price, out decimal priceValue))
            priceValue = 500;

        var row = await Application.Current.MainPage.DisplayPromptAsync(
            "Ряд", "Введите номер ряда (1-10):", "Далее", "Отмена", "1");
        if (string.IsNullOrWhiteSpace(row)) return;

        if (!int.TryParse(row, out int rowValue) || rowValue < 1 || rowValue > 10)
            rowValue = 1;

        var place = await Application.Current.MainPage.DisplayPromptAsync(
            "Место", "Введите номер места (1-20):", "Сохранить", "Отмена", "1");
        if (string.IsNullOrWhiteSpace(place)) return;

        if (!int.TryParse(place, out int placeValue) || placeValue < 1 || placeValue > 20)
            placeValue = 1;

        var ticket = new Ticket
        {
            IdSession = selectedSession.IdSession,
            IdMovie = selectedSession.IdMovie,
            Category = selectedCategory,
            Price = priceValue,
            Sold = "Не продан",
            Row = rowValue,
            Place = placeValue
        };

        await database.SaveTicketAsync(ticket);
        await LoadTickets();
    }

    private async Task EditTicket(Ticket ticket)
    {
        if (ticket == null) return;

        await Application.Current!.MainPage!.DisplayAlert("Информация",
            $"Билет: Ряд {ticket.Row}, Место {ticket.Place}\nЦена: {ticket.Price} руб.\nСтатус: {ticket.Sold}", "OK");
    }

    private async Task DeleteTicket(Ticket ticket)
    {
        if (ticket == null) return;

        bool result = await Application.Current!.MainPage!.DisplayAlert(
            "Подтверждение удаления",
            $"Удалить билет?\nРяд: {ticket.Row}, Место: {ticket.Place}",
            "Удалить", "Отмена");

        if (!result) return;

        var database = new DatabaseService();
        await database.DeleteTicketAsync(ticket);
        await LoadTickets();
        await Application.Current.MainPage.DisplayAlert("Успешно", "Билет удален", "OK");
    }

    private async Task SellTicket(Ticket ticket)
    {
        if (ticket == null) return;

        bool result = await Application.Current!.MainPage!.DisplayAlert(
            "Продажа билета",
            $"Продать билет?\nРяд: {ticket.Row}, Место: {ticket.Place}\nЦена: {ticket.Price} руб.",
            "Продать", "Отмена");

        if (!result) return;

        ticket.Sold = "Продан";
        var database = new DatabaseService();
        await database.SaveTicketAsync(ticket);
        await LoadTickets();
        await Application.Current.MainPage.DisplayAlert("Успешно", "Билет продан", "OK");
    }
}