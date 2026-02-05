namespace CinemaApp.Services;

public interface IDialogService
{
    Task<bool> ShowConfirmationDialog(string title, string message, string accept = "Да", string cancel = "Нет");
    Task ShowAlertDialog(string title, string message, string cancel = "OK");
}

public class DialogService : IDialogService
{
    public async Task<bool> ShowConfirmationDialog(string title, string message, string accept = "Да", string cancel = "Нет")
    {
        return await Application.Current!.MainPage!.DisplayAlert(title, message, accept, cancel);
    }

    public async Task ShowAlertDialog(string title, string message, string cancel = "OK")
    {
        await Application.Current!.MainPage!.DisplayAlert(title, message, cancel);
    }
}