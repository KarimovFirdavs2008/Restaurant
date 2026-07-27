using FluentValidation;
using WebApplication2.DTOs;


namespace WebApplication2.Validators;

public class UserValidator: AbstractValidator<UserDto>
{
    public UserValidator()
    {
        RuleFor(x=>x.UserName)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(30);
        RuleFor(x=>x.Password)
            .NotEmpty()
            .MinimumLength(8)
            .MaximumLength(100)
            .Matches("[A-Z]").WithMessage("Пароль должен содержать заглавную букву.")
            .Matches("[0-9]").WithMessage("Пароль должен содержать цифру.");
    }
}