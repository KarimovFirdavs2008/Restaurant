using AutoMapper;
using WebApplication2.DTOs;
using WebApplication2.Models;


namespace WebApplication2.Services.Mappings;

public class EmployeeProfile : Profile
{
    public EmployeeProfile()
    {
        CreateMap<EmployeeDto, Employee>();
    }
}