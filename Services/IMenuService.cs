using WebApplication2.DTOs;
using WebApplication2.Models;

namespace WebApplication2.Services;

public interface IMenuService
{
    Task<List<Menu>> GetAllAsync();
    Task<Menu?> GetByIdAsync(int id);
    Task<Menu> CreateAsync(MenuDto dto);
    Task<Menu?> UpdateAsync(int id, MenuDto dto);
    Task<bool> DeleteAsync(int id);
}