using System.Globalization;
using System.Windows.Data;
using RestaurantOrderSystem.Models;

namespace RestaurantOrderSystem.Converters;

public class OrderStatusToUkrainianConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value switch
        {
            OrderStatus.New => "Нове",
            OrderStatus.InProgress => "В процесі",
            OrderStatus.Completed => "Завершено",
            OrderStatus.Cancelled => "Скасовано",
            _ => string.Empty
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value?.ToString() switch
        {
            "Нове" => OrderStatus.New,
            "В процесі" => OrderStatus.InProgress,
            "Завершено" => OrderStatus.Completed,
            "Скасовано" => OrderStatus.Cancelled,
            _ => Binding.DoNothing
        };
    }
}
