using FluentValidation;
using WebApplication2.DTOs;

namespace WebApplication2.Validators;

public class DeliveryValidator: AbstractValidator<DeliveryDto>
{
    public DeliveryValidator()
    {
        RuleFor(x=>x.PhoneNumber).NotEmpty().MaximumLength(30);
        RuleFor(x=>x.Address).NotEmpty().MaximumLength(100);
        RuleFor(x=>x.Transport).NotEmpty().MaximumLength(100);
        RuleFor(x=>x.EmployeeId).NotEmpty().NotNull();
        RuleFor(x=>x.MenuId).NotEmpty().NotNull();
    }
}