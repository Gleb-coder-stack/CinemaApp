using System.Globalization;

namespace CinemaApp.Converters;

public class SoldToColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is string status)
        {
            return status == "Продан" ? Color.FromArgb("#E8F5E8") : Color.FromArgb("#FFF3E0");
        }
        return Colors.Transparent;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}