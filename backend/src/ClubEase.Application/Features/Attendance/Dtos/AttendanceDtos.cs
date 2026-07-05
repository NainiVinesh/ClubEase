namespace ClubEase.Application.Features.Attendance.Dtos;

/// <summary>Marks a registered student present. The member resolves the event via its QR token.</summary>
public record CheckInRequest(Guid QrToken, string RollNumber);

public record AttendanceDto(
    Guid Id,
    Guid EventId,
    Guid EventRegistrationId,
    string StudentName,
    string RollNumber,
    DateTime ScannedAt,
    string MarkedByName);
