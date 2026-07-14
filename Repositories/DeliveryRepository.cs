using WebApplication2.Models;
using WebApplication2.Interfaces;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;

namespace WebApplication2.Repositories;

public class DeliveryRepository : IDeliveryRepository
{
    private readonly AppDbContext _context;
    public DeliveryRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<List<Delivery>> GetAllAsync()
    {
        return _context.Deliveries.ToListAsync();
    }

    public Task<Delivery?> GetByIdAsync(int id)
    {
        return _context.Deliveries.FirstOrDefaultAsync(x=>x.Id == id);
    }

    public async Task<Delivery> CreateAsync(Delivery delivery)
    {
        _context.Deliveries.Add(delivery);
        await  _context.SaveChangesAsync();
        return delivery;
    }

    public async Task<Delivery?> UpdateAsync(int id, Delivery delivery)
    {
        await _context.SaveChangesAsync();
        return delivery;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var delivery = await _context.Deliveries.FindAsync(id);
        if (delivery == null)
            return false;
        _context.Deliveries.Remove(delivery);
        await _context.SaveChangesAsync();
        return true;
    }
}