using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CinemaApp.Models;
using CinemaApp.Services;
using Microsoft.Maui.Controls;

namespace CinemaApp.Views;

public partial class TicketsPage : ContentPage
{
    private readonly DatabaseService _databaseService = new();
    private List<Ticket> _currentTickets = new();

    public TicketsPage()
    {
        InitializeComponent();
        LoadTickets();
    }

    private async Task LoadTickets()
    {
        try
        {
            _currentTickets = await _databaseService.GetTicketsAsync();
            TicketsCollection.ItemsSource = _currentTickets;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", $"Не удалось загрузить билеты: {ex.Message}", "OK");
        }
    }

    // Важно: метод должен быть точно с таким именем и сигнатурой
    private async void OnLoadTicketsClicked(object sender, EventArgs e)
    {
        await LoadTickets();
    }

    // Важно: метод должен быть точно с таким именем и сигнатурой
    private async void OnAddTicketClicked(object sender, EventArgs e)
    {
        var database = new DatabaseService();
        var sessions = await database.GetSessionsAsync();

        if (!sessions.Any())
        {
            await DisplayAlert("Ошибка", "Сначала добавьте сеансы", "OK");
            return;
        }

        var sessionOptions = sessions.Select(s =>
            $"{s.Movie?.MovieTitle} - {s.DataSession} {s.Start}").ToArray();
        var selectedOption = await DisplayActionSheet("Выберите сеанс", "Отмена", null, sessionOptions);

        if (selectedOption == "Отмена" || string.IsNullOrEmpty(selectedOption))
            return;

        var selectedSession = sessions.FirstOrDefault(s =>
            $"{s.Movie?.MovieTitle} - {s.DataSession} {s.Start}" == selectedOption);
        if (selectedSession == null) return;

        var categories = new[] { "Стандарт", "VIP", "Премиум" };
        var selectedCategory = await DisplayActionSheet("Выберите категорию", "Отмена", null, categories);

        if (selectedCategory == "Отмена" || string.IsNullOrEmpty(selectedCategory))
            return;

        var priceText = await DisplayPromptAsync("Цена", "Введите цену:", "Далее", "Отмена", "500");
        if (string.IsNullOrWhiteSpace(priceText)) return;

        if (!decimal.TryParse(priceText, out decimal priceValue))
            priceValue = 500;

        var rowText = await DisplayPromptAsync("Ряд", "Введите номер ряда (1-10):", "Далее", "Отмена", "1");
        if (string.IsNullOrWhiteSpace(rowText)) return;

        if (!int.TryParse(rowText, out int rowValue) || rowValue < 1 || rowValue > 10)
            rowValue = 1;

        var placeText = await DisplayPromptAsync("Место", "Введите номер места (1-20):", "Сохранить", "Отмена", "1");
        if (string.IsNullOrWhiteSpace(placeText)) return;

        if (!int.TryParse(placeText, out int placeValue) || placeValue < 1 || placeValue > 20)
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

        await _databaseService.SaveTicketAsync(ticket);
        await LoadTickets();
    }

    private async void OnSellTicketClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.BindingContext is Ticket ticket)
        {
            if (ticket.Sold == "Продан")
            {
                await DisplayAlert("Информация", "Билет уже продан", "OK");
                return;
            }

            bool result = await DisplayAlert("Продажа билета",
                $"Продать билет?\nРяд: {ticket.Row}, Место: {ticket.Place}\nЦена: {ticket.Price} руб.",
                "Продать", "Отмена");

            if (!result) return;

            ticket.Sold = "Продан";
            await _databaseService.SaveTicketAsync(ticket);
            await LoadTickets();
            await DisplayAlert("Успешно", "Билет продан", "OK");
        }
    }

    private async void OnEditTicketClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.BindingContext is Ticket ticket)
        {
            await DisplayAlert("Информация",
                $"Билет: Ряд {ticket.Row}, Место {ticket.Place}\n" +
                $"Категория: {ticket.Category}\n" +
                $"Цена: {ticket.Price} руб.\n" +
                $"Статус: {ticket.Sold}", "OK");
        }
    }

    private async void OnDeleteTicketClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.BindingContext is Ticket ticket)
        {
            bool result = await DisplayAlert("Подтверждение удаления",
                $"Удалить билет?\nРяд: {ticket.Row}, Место: {ticket.Place}",
                "Удалить", "Отмена");

            if (!result) return;

            await _databaseService.DeleteTicketAsync(ticket);
            await LoadTickets();
            await DisplayAlert("Успешно", "Билет удален", "OK");
        }
    }
}