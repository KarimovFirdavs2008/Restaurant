using FluentValidation;
using WebApplication2.DTOs;


namespace WebApplication2.Validators;

public class EmployeeValidator: AbstractValidator<EmployeeDto>
{
    public EmployeeValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(10);
        RuleFor(x => x.Surname).NotEmpty().MaximumLength(10);
        RuleFor(x=>x.Age).InclusiveBetween(18,70);
        RuleFor(x=>x.Email).NotEmpty().EmailAddress();
        RuleFor(x=>x.PhoneNumber).NotEmpty().MaximumLength(30);
        RuleFor(x=>x.Address).NotEmpty().MaximumLength(100);
        RuleFor(x=>x.Profession).NotEmpty().MaximumLength(100);
        RuleFor(x=>x.Experience).NotEmpty().MaximumLength(100);
        RuleFor(x=>x.Gender).NotEmpty().MaximumLength(100);
    }
    
}