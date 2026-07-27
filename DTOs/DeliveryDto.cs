namespace WebApplication2.DTOs;

public class DeliveryDto
{
    public string PhoneNumber { get; set; } = "";
    public string Address { get; set; } = "";
    public string Transport { get; set; } = "";
    public int EmployeeId { get; set; }
    public int MenuId { get; set; }
}