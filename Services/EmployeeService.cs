using WebApplication2.DTOs;
using WebApplication2.Models;
using WebApplication2.Interfaces;
using AutoMapper;


namespace WebApplication2.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IMapper _mapper;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly ILogger<EmployeeService> _logger;
    public EmployeeService(IMapper mapper, IEmployeeRepository employeeRepository, ILogger<EmployeeService> logger)
    {
        _mapper = mapper;
        _employeeRepository = employeeRepository;
        _logger = logger;
    }
    public Task<List<Employee>> GetAllAsync()
    {
        _logger.LogInformation("Получение списка сотрудников");
        return _employeeRepository.GetAllAsync();
    }
    public Task<Employee?> GetByIdAsync(int id)
    {
        _logger.LogInformation(
            "Получение сотрудника с Id = {Id}",
            id);
        return _employeeRepository.GetByIdAsync(id);
    }
    public async Task<Employee> CreateAsync(EmployeeDto dto)
    {
        _logger.LogInformation("Создание сотрудников");
        var employee = _mapper.Map<Employee>(dto);
        return await _employeeRepository.CreateAsync(employee);
    }
    public async Task<Employee?> UpdateAsync(int id, EmployeeDto dto)
    {
        _logger.LogInformation("Обновление сотрудника с Id = {Id}", id);
        var employee = await _employeeRepository.GetByIdAsync(id);
        if (employee == null)
            return null;
        _mapper.Map(dto, employee);
        return await _employeeRepository.UpdateAsync(id, employee);
    }
    public async Task<bool> DeleteAsync(int id)
    {
        _logger.LogInformation(
            "Удаление сотрудника с Id = {Id}",
            id);
        return await _employeeRepository.DeleteAsync(id);
    }
}