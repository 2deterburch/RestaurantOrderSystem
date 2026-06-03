using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace RestaurantOrderSystem.Converters;

public class DishImagePathConverter : IValueConverter
{
    private const string PlaceholderPath =
        "pack://application:,,,/Resources/Images/placeholder.png";

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        try
        {
            var path = value?.ToString();

            if (string.IsNullOrWhiteSpace(path))
            {
                return new BitmapImage(
                    new Uri(PlaceholderPath, UriKind.Absolute));
            }

            return new BitmapImage(
                new Uri(path, UriKind.Absolute));
        }
        catch
        {
            return new BitmapImage(
                new Uri(PlaceholderPath, UriKind.Absolute));
        }
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return Binding.DoNothing;
    }
}