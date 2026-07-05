namespace ClubEase.Application.Features.Dashboard.Dtos;

public record StatCard(string Label, int Value);

public record ChartPoint(string Label, int Value);

/// <summary>Aggregated metrics tailored to the requesting user's role.</summary>
public record DashboardDto(
    string Role,
    IReadOnlyList<StatCard> Stats,
    IReadOnlyList<ChartPoint> EventsByStatus,
    IReadOnlyList<ChartPoint> RegistrationsByClub);
