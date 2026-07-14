using System.ComponentModel.DataAnnotations;
namespace WebApplication2.Models;

public class Employee
{
    public int Id { get; set; } 
    [Required]
    [MaxLength(10)]
    public string Name { get; set; } = "";
    [Required]
    [MaxLength(10)]
    public string Surname { get; set; } = "";
    public int Age { get; set; }
    [MaxLength(30)]
    public string PhoneNumber { get; set; } = "";
    [MaxLength(50)]
    public string Email { get; set; } = "";
    [MaxLength(50)]
    public string Address { get; set; } = "";
    [MaxLength(50)]
    public string Profession { get; set; } = "";
    [MaxLength(100)]
    public string Experience { get; set; } = "";
    public DateTime BirthDate { get; set; } 
    [MaxLength(100)]
    public string Gender { get; set; } = "";
    public ICollection<Delivery> Deliveries { get; set; } = new List<Delivery>();

}