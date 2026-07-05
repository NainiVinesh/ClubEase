namespace ClubEase.Application.Common.Interfaces;

/// <summary>Generates QR code images encoding event check-in payloads.</summary>
public interface IQrCodeService
{
    /// <summary>Returns a PNG QR code encoding <paramref name="payload"/> as a base64 data URI.</summary>
    string GeneratePngDataUri(string payload);
}
