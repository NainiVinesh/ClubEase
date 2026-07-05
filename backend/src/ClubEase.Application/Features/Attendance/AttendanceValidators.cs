using ClubEase.Application.Features.Attendance.Dtos;
using FluentValidation;

namespace ClubEase.Application.Features.Attendance;

public class CheckInRequestValidator : AbstractValidator<CheckInRequest>
{
    public CheckInRequestValidator()
    {
        RuleFor(x => x.QrToken).NotEmpty();
        RuleFor(x => x.RollNumber).NotEmpty().MaximumLength(50);
    }
}
