using FluentValidation;
using RayTrace.Application.DTOs;

namespace RayTrace.Application.Validators;

public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty().WithMessage("kullanici adi bos olamaz")
            .MinimumLength(3).WithMessage("kullanici adi en az 3 karakter olmali");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("sifre bos olamaz")
            .MinimumLength(4).WithMessage("sifre en az 4 karakter olmali");
    }
}
