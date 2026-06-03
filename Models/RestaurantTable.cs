using System.ComponentModel.DataAnnotations;

namespace RestaurantOrderSystem.Models;

public class RestaurantTable
{
    public int Id { get; set; }

    [Range(1, 999)]
    public int Number { get; set; }

    public string TableNumber => Number.ToString();

    public string DisplayName => $"Столик {TableNumber}";

    [Range(1, 30)]
    public int Seats { get; set; }

    public TableStatus Status { get; set; } = TableStatus.Free;

    public string StatusDisplay => Status switch
    {
        TableStatus.Free => "Вільний",
        TableStatus.Occupied => "Зайнятий",
        TableStatus.Reserved => "Зарезервований",
        _ => Status.ToString()
    };

    public ICollection<Order> Orders { get; set; } = new List<Order>();

    public override string ToString()
    {
        return DisplayName;
    }
}
