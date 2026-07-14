using WebApplication2.DTOs;
using WebApplication2.Models;

namespace WebApplication2.Services;

public interface IDeliveryService 
{
    Task<List<Delivery>> GetAllAsync();
    Task<Delivery?> GetByIdAsync(int id);
    Task<Delivery> CreateAsync(DeliveryDto dto);
    Task<Delivery?> UpdateAsync(int id, DeliveryDto dto);
    Task<bool> DeleteAsync(int id);
}