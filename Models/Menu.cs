using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models;

public class Menu
{
    public int Id { get; set; }
    [MaxLength(50)]
    public string Name { get; set; } = "";
    [MaxLength(50)]
    public string Description { get; set; } = "";
    public MenuType Type { get; set; }
    public enum MenuType
    {
        Food,
        Drink,
        Dessert
    }
    public int Price { get; set; }
    public ICollection<Delivery> Deliveries { get; set; } = new List<Delivery>();
}