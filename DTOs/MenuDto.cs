namespace WebApplication2.DTOs;

public class MenuDto
{
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public MenuType Type { get; set; }
    public enum MenuType
    {
        Food,
        Drink,
        Dessert
    }
    public int Price { get; set; }
}