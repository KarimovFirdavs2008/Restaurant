using WebApplication2.Models;
using WebApplication2.DTOs;

namespace WebApplication2.Services;

public interface IEmployeeService
{
    Task<List<Employee>> GetAllAsync();
    Task<Employee?> GetByIdAsync(int id);
    Task<Employee> CreateAsync(EmployeeDto dto);
    Task<Employee?> UpdateAsync(int id, EmployeeDto dto);
    Task<bool> DeleteAsync(int id);
}