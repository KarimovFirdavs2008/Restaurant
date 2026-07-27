using System.ComponentModel.DataAnnotations;
namespace WebApplication2.Models;

public class Delivery
{
    public int Id { get; set; } 
    [MaxLength(50)]
    public string PhoneNumber { get; set; } = "";
    [MaxLength(50)]
    public string Address { get; set; } = "";
    [MaxLength(50)]
    public string Transport { get; set; } = "";
    public int EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;
    public int MenuId { get; set; }
    public Menu Menu { get; set; } = null!;
}