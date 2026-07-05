using ClubEase.Domain.Enums;

namespace ClubEase.Application.Features.Events.Dtos;

public record EventDto(
    Guid Id,
    string Title,
    string Description,
    string Category,
    string Venue,
    DateTime StartDate,
    DateTime EndDate,
    DateTime RegistrationDeadline,
    int MaxParticipants,
    string? PosterImageUrl,
    EventStatus Status,
    string? RejectionReason,
    Guid ClubId,
    string ClubName,
    string CreatedByName,
    int RegistrationCount,
    int AttendanceCount,
    DateTime CreatedAt);

/// <summary>Public projection exposed to guest students (approved events only).</summary>
public record PublicEventDto(
    Guid Id,
    string Title,
    string Description,
    string Category,
    string Venue,
    DateTime StartDate,
    DateTime EndDate,
    DateTime RegistrationDeadline,
    int MaxParticipants,
    string? PosterImageUrl,
    Guid ClubId,
    string ClubName,
    int RegistrationCount,
    bool RegistrationOpen);

public record CreateEventRequest(
    string Title,
    string Description,
    string Category,
    string Venue,
    DateTime StartDate,
    DateTime EndDate,
    DateTime RegistrationDeadline,
    int MaxParticipants,
    string? PosterImageUrl);

public record UpdateEventRequest(
    string Title,
    string Description,
    string Category,
    string Venue,
    DateTime StartDate,
    DateTime EndDate,
    DateTime RegistrationDeadline,
    int MaxParticipants,
    string? PosterImageUrl);

public record RejectEventRequest(string Reason);

public record EventQrDto(
    Guid EventId,
    string Title,
    Guid QrToken,
    string QrImageDataUri);
