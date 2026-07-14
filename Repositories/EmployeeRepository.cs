using WebApplication2.Models;
using WebApplication2.Interfaces;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;


namespace WebApplication2.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly AppDbContext _db;
    public EmployeeRepository(AppDbContext db)
    {
        _db = db;
    }
    public Task<List<Employee>> GetAllAsync()
    {
        return  _db.Employees.ToListAsync();
    }
    public Task<Employee?> GetByIdAsync(int id)
    {
        return _db.Employees.FirstOrDefaultAsync(e => e.Id == id);
    }
    public async Task<Employee> CreateAsync(Employee employee)
    {
        _db.Employees.Add(employee);
        await _db.SaveChangesAsync();
        return employee;
    }
    public async Task<Employee?> UpdateAsync(int id, Employee employee)
    {
        await _db.SaveChangesAsync();
        return employee;
    }
    public async Task<bool> DeleteAsync(int id)
    {
        var employee = await _db.Employees.FindAsync(id);
        if (employee == null)
            return false;
        _db.Employees.Remove(employee);
        await _db.SaveChangesAsync();
        return true;
    }
}