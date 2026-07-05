using AutoMapper;
using ClubEase.Application.Features.Attendance.Dtos;
using ClubEase.Application.Features.Auth.Dtos;
using ClubEase.Application.Features.Clubs.Dtos;
using ClubEase.Application.Features.Events.Dtos;
using ClubEase.Application.Features.Recruitment.Dtos;
using ClubEase.Application.Features.Registrations.Dtos;
using ClubEase.Domain.Entities;

namespace ClubEase.Application.Common.Mapping;

/// <summary>
/// Central AutoMapper configuration. All projections are safe for EF Core <c>ProjectTo</c>.
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<User, UserDto>()
            .ForCtorParam(nameof(UserDto.ClubName), o => o.MapFrom(s => s.Club != null ? s.Club.Name : null));

        CreateMap<Club, ClubDto>()
            .ForCtorParam(nameof(ClubDto.FacultyCoordinatorName),
                o => o.MapFrom(s => s.FacultyCoordinator != null ? s.FacultyCoordinator.FullName : null))
            .ForCtorParam(nameof(ClubDto.PresidentName),
                o => o.MapFrom(s => s.President != null ? s.President.FullName : null))
            .ForCtorParam(nameof(ClubDto.MemberCount), o => o.MapFrom(s => s.Members.Count))
            .ForCtorParam(nameof(ClubDto.EventCount), o => o.MapFrom(s => s.Events.Count));

        CreateMap<Event, EventDto>()
            .ForCtorParam(nameof(EventDto.ClubName), o => o.MapFrom(s => s.Club.Name))
            .ForCtorParam(nameof(EventDto.CreatedByName), o => o.MapFrom(s => s.CreatedBy.FullName))
            .ForCtorParam(nameof(EventDto.RegistrationCount), o => o.MapFrom(s => s.Registrations.Count))
            .ForCtorParam(nameof(EventDto.AttendanceCount), o => o.MapFrom(s => s.Attendances.Count));

        CreateMap<Event, PublicEventDto>()
            .ForCtorParam(nameof(PublicEventDto.ClubName), o => o.MapFrom(s => s.Club.Name))
            .ForCtorParam(nameof(PublicEventDto.RegistrationCount), o => o.MapFrom(s => s.Registrations.Count))
            .ForCtorParam(nameof(PublicEventDto.RegistrationOpen),
                o => o.MapFrom(s => s.RegistrationDeadline > DateTime.UtcNow && s.Registrations.Count < s.MaxParticipants));

        CreateMap<RecruitmentApplication, RecruitmentApplicationDto>()
            .ForCtorParam(nameof(RecruitmentApplicationDto.ClubName), o => o.MapFrom(s => s.Club.Name));

        CreateMap<EventRegistration, EventRegistrationDto>()
            .ForCtorParam(nameof(EventRegistrationDto.EventTitle), o => o.MapFrom(s => s.Event.Title))
            .ForCtorParam(nameof(EventRegistrationDto.Attended), o => o.MapFrom(s => s.Attendance != null));

        CreateMap<Domain.Entities.Attendance, AttendanceDto>()
            .ForCtorParam(nameof(AttendanceDto.StudentName), o => o.MapFrom(s => s.EventRegistration.Name))
            .ForCtorParam(nameof(AttendanceDto.RollNumber), o => o.MapFrom(s => s.EventRegistration.RollNumber))
            .ForCtorParam(nameof(AttendanceDto.MarkedByName), o => o.MapFrom(s => s.MarkedBy.FullName));
    }
}
