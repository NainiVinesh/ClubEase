namespace ClubEase.Application.Features.Registrations.Dtos;

public record EventRegistrationDto(
    Guid Id,
    Guid EventId,
    string EventTitle,
    string Name,
    string RollNumber,
    string Branch,
    int Year,
    string Email,
    string Phone,
    bool Attended,
    DateTime CreatedAt);

/// <summary>Submitted by guest students; no authentication required.</summary>
public record CreateEventRegistrationRequest(
    string Name,
    string RollNumber,
    string Branch,
    int Year,
    string Email,
    string Phone);
