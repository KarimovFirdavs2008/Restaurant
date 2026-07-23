using AutoMapper;
using WebApplication2.Interfaces;
using WebApplication2.Models;
using WebApplication2.DTOs;

namespace WebApplication2.Services;

public class MenuService : IMenuService
{
    private readonly IMapper _mapper;
    private readonly IMenuRepository _menuRepository;
    private readonly ILogger<MenuService> _logger;
    public MenuService(IMenuRepository menuRepository, IMapper mapper,  ILogger<MenuService> logger)
    {
        _menuRepository = menuRepository;
        _mapper = mapper;
        _logger = logger;
    }
    public Task<List<Menu>> GetAllAsync()
    {
        _logger.LogInformation("Получение списка меню");
        return _menuRepository.GetAllAsync();
    }
    public Task<Menu?> GetByIdAsync(int id)
    {
        _logger.LogInformation("Получение доставок с Id = {ID}", id);
        return _menuRepository.GetByIdAsync(id);
    }

    public Task<Menu> CreateAsync(MenuDto dto)
    {
        _logger.LogInformation("Создание меню");
        var menu = _mapper.Map<Menu>(dto);
        return _menuRepository.CreateAsync(menu);
    }

    public async Task<Menu?> UpdateAsync(int id, MenuDto dto)
    {
        _logger.LogInformation("Обновление меню с Id = {ID}", id);
        var menu = await _menuRepository.GetByIdAsync(id);
        if (menu == null)
            return null;
        _mapper.Map(dto, menu);
        return await _menuRepository.UpdateAsync(id,menu);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        _logger.LogInformation("Удаление меня с Id = {ID}", id);
        return await _menuRepository.DeleteAsync(id);
    }
}
