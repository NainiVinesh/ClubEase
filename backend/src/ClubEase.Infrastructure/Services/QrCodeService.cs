using ClubEase.Application.Common.Interfaces;
using QRCoder;

namespace ClubEase.Infrastructure.Services;

/// <summary>Generates QR codes using QRCoder and returns them as base64 PNG data URIs.</summary>
public class QrCodeService : IQrCodeService
{
    public string GeneratePngDataUri(string payload)
    {
        using var generator = new QRCodeGenerator();
        using var data = generator.CreateQrCode(payload, QRCodeGenerator.ECCLevel.Q);
        var png = new PngByteQRCode(data);
        var bytes = png.GetGraphic(20);
        return $"data:image/png;base64,{Convert.ToBase64String(bytes)}";
    }
}
