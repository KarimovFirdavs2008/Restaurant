using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models;

public class Delivery
{
    public int Id { get; set; } 
    [Required]
    [MaxLength(100)]
    public string PhoneNumber { get; set; } = "";
    [Required]
    [MaxLength(100)]
    public string Address { get; set; } = "";
    [Required]
    [MaxLength(100)]
    public string Transport { get; set; } = "";
    public int EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;
}