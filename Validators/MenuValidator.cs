using FluentValidation;
using WebApplication2.DTOs;


namespace WebApplication2.Validators;

public class MenuValidator : AbstractValidator<MenuDto>
{
    public MenuValidator()
    {
        RuleFor(x=>x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x=>x.Description).NotEmpty().MaximumLength(100);
        RuleFor(x=>x.Price).NotEmpty().GreaterThan(0);
    }
}