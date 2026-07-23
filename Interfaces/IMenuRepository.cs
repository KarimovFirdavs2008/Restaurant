using WebApplication2.Models;

namespace WebApplication2.Interfaces;

public interface IMenuRepository
{
    public Task<List<Menu>> GetAllAsync();
    public Task<Menu?> GetByIdAsync(int id);
    public Task<Menu> CreateAsync(Menu menu);
    public Task<Menu?> UpdateAsync(int id, Menu menu);
    public Task<bool> DeleteAsync(int id); 
}