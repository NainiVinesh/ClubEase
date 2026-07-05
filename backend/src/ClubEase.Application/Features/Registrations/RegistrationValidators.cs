using ClubEase.Application.Features.Registrations.Dtos;
using FluentValidation;

namespace ClubEase.Application.Features.Registrations;

public class CreateEventRegistrationRequestValidator : AbstractValidator<CreateEventRegistrationRequest>
{
    public CreateEventRegistrationRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.RollNumber).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Branch).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Year).InclusiveBetween(1, 6);
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Phone).NotEmpty().MaximumLength(20);
    }
}
