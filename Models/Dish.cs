using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace RestaurantOrderSystem.Models;

public class Dish
{
    private static readonly CultureInfo UkrainianCulture = new("uk-UA");
    public int Id { get; set; }
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    [Range(0.01, 100000)]
    public decimal Price { get; set; }
    [Required, MaxLength(50)]
    public string Category { get; set; } = string.Empty;
    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;
    [MaxLength(260)]
    public string ImagePath { get; set; } = string.Empty;
    public bool IsAvailable { get; set; } = true;
    public string PriceDisplay => $"{Price.ToString("N0", UkrainianCulture)} грн";
    public string AvailabilityDisplay => IsAvailable ? "Доступна" : "Недоступна";
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public override string ToString()
    {
        return Name;
    }
}
