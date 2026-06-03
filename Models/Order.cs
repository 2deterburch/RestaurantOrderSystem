using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;

namespace RestaurantOrderSystem.Models;

public class Order
{
    private static readonly CultureInfo UkrainianCulture = new("uk-UA");
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public int TableId { get; set; }
    public RestaurantTable? Table { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.New;
    public string StatusDisplay => Status switch
    {
        OrderStatus.New => "Нове",
        OrderStatus.InProgress => "В процесі",
        OrderStatus.Completed => "Завершено",
        OrderStatus.Cancelled => "Скасовано",
        _ => Status.ToString()
    };

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime OrderDate => CreatedAt;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
    [Column(TypeName = "decimal(10,2)")]
    public decimal TotalAmount { get; set; }
    public string TotalAmountDisplay => $"{TotalAmount.ToString("N2", UkrainianCulture)} грн";
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}
