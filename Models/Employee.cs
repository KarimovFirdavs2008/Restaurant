namespace WebApplication2.Models;

public class Employee
{
    public int Id { get; set; } 
    
    public string Name { get; set; } = "";
   
    public string Surname { get; set; } = "";
    
    public int Age { get; set; }
    
    public string PhoneNumber { get; set; } = "";
   
    public string Email { get; set; } = "";
   
    public string Address { get; set; } = "";
    
    public string Profession { get; set; } = "";
   
    public string Experience { get; set; } = "";
    public DateTime BirthDate { get; set; } 
    
    public string Gender { get; set; } = "";
    public ICollection<Delivery> Deliveries { get; set; } = new List<Delivery>();
}