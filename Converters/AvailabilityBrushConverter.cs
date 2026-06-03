using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace RestaurantOrderSystem.Converters;

public class AvailabilityBrushConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value is bool isAvailable && isAvailable
            ? new SolidColorBrush(Color.FromRgb(52, 211, 153))
            : new SolidColorBrush(Color.FromRgb(248, 113, 113));
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return Binding.DoNothing;
    }
}
