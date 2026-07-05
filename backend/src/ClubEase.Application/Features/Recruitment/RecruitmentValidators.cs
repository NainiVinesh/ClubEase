using ClubEase.Application.Features.Recruitment.Dtos;
using FluentValidation;

namespace ClubEase.Application.Features.Recruitment;

public class CreateRecruitmentApplicationRequestValidator : AbstractValidator<CreateRecruitmentApplicationRequest>
{
    public CreateRecruitmentApplicationRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.RollNumber).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Branch).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Year).InclusiveBetween(1, 6);
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Phone).NotEmpty().MaximumLength(20);
        RuleFor(x => x.InterestedDomain).NotEmpty().MaximumLength(150);
        RuleFor(x => x.WhyJoin).NotEmpty().MaximumLength(2000);
    }
}

public class UpdateApplicationStatusRequestValidator : AbstractValidator<UpdateApplicationStatusRequest>
{
    public UpdateApplicationStatusRequestValidator()
    {
        RuleFor(x => x.Status).IsInEnum();
    }
}
