using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Interfaces;
using WebApplication2.Models;

namespace WebApplication2.Repositories;

public class MenuRepository : IMenuRepository
{
    private readonly AppDbContext _context;
    public MenuRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<List<Menu>> GetAllAsync()
    {
        return _context.Menus.ToListAsync();
    }

    public Task<Menu?> GetByIdAsync(int id)
    {
        return _context.Menus.FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<Menu> CreateAsync(Menu menu)
    {
        _context.Menus.Add(menu);
        await _context.SaveChangesAsync();
        return menu;
    }

    public async Task<Menu?> UpdateAsync(int id, Menu menu)
    {
        await _context.SaveChangesAsync();
        return menu;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var menu = await _context.Menus.FindAsync(id);
        if (menu == null)
            return false;
        _context.Menus.Remove(menu);
        await _context.SaveChangesAsync();
        return true;
    }
}