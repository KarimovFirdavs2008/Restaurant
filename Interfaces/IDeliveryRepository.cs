using WebApplication2.Models;
namespace WebApplication2.Interfaces;

public interface IDeliveryRepository
{
    Task<List<Delivery>> GetAllAsync();
    Task<Delivery?> GetByIdAsync(int id);
    Task<Delivery> CreateAsync(Delivery delivery);
    Task<Delivery?> UpdateAsync(int id, Delivery delivery);
    Task<bool> DeleteAsync(int id);
}