using System.Reflection;
using ClubEase.Application.Features.Attendance;
using ClubEase.Application.Features.Auth;
using ClubEase.Application.Features.Clubs;
using ClubEase.Application.Features.Dashboard;
using ClubEase.Application.Features.Events;
using ClubEase.Application.Features.Recruitment;
using ClubEase.Application.Features.Registrations;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace ClubEase.Application;

/// <summary>Registers Application-layer services, validators and mappings.</summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        services.AddAutoMapper(assembly);
        services.AddValidatorsFromAssembly(assembly);

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IClubService, ClubService>();
        services.AddScoped<IEventService, EventService>();
        services.AddScoped<IRecruitmentService, RecruitmentService>();
        services.AddScoped<IRegistrationService, RegistrationService>();
        services.AddScoped<IAttendanceService, AttendanceService>();
        services.AddScoped<IDashboardService, DashboardService>();

        return services;
    }
}
