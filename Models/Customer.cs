using System.ComponentModel.DataAnnotations;

namespace RestaurantOrderSystem.Models;

public class Customer
{
    public int Id { get; set; }
    [Required, MaxLength(100)]
    public string FullName { get; set; } = string.Empty;
    public string DisplayName => FullName;
    [Required, MaxLength(20), Phone]
    public string Phone { get; set; } = string.Empty;
    [MaxLength(300)]
    public string? Notes { get; set; }
    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public override string ToString()
    {
        return FullName;
    }
}
