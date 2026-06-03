using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace RestaurantOrderSystem.Converters;

public class CategoryBadgeBrushConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value?.ToString() switch
        {
            "Бургери" => new SolidColorBrush(Color.FromRgb(245, 158, 11)),
            "Напої" => new SolidColorBrush(Color.FromRgb(14, 165, 233)),
            "Десерти" => new SolidColorBrush(Color.FromRgb(236, 72, 153)),
            "Салати" => new SolidColorBrush(Color.FromRgb(34, 197, 94)),
            "Піца" => new SolidColorBrush(Color.FromRgb(239, 68, 68)),
            "Суші" => new SolidColorBrush(Color.FromRgb(168, 85, 247)),
            _ => new SolidColorBrush(Color.FromRgb(52, 211, 153))
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return Binding.DoNothing;
    }
}
