using WebApplication2.DTOs;
using WebApplication2.Models;
using WebApplication2.Interfaces;
using AutoMapper;


namespace WebApplication2.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IMapper _mapper;
    private readonly IEmployeeRepository _employeeRepository;
    public EmployeeService(IMapper mapper, IEmployeeRepository employeeRepository)
    {
        _mapper = mapper;
        _employeeRepository = employeeRepository;
    }
    public Task<List<Employee>> GetAllAsync()
    {
        return _employeeRepository.GetAllAsync();
    }
    public Task<Employee?> GetByIdAsync(int id)
    {
        return _employeeRepository.GetByIdAsync(id);
    }
    public async Task<Employee> CreateAsync(EmployeeDto dto)
    {
        var employee = _mapper.Map<Employee>(dto);
        return await _employeeRepository.CreateAsync(employee);
    }
    public async Task<Employee?> UpdateAsync(int id, EmployeeDto dto)
    {
        var employee = await _employeeRepository.GetByIdAsync(id);
        if (employee == null)
            return null;
        _mapper.Map(dto, employee);
        return await _employeeRepository.UpdateAsync(id, employee);
    }
    public async Task<bool> DeleteAsync(int id)
    {
        return await _employeeRepository.DeleteAsync(id);
    }
}