using QRCoder;
using MIMETAWebAPI.Application.QRCodes.Interfaces;

namespace MIMETAWebAPI.Application.QRCodes.Services
{
    public class QRCodeService : IQRCodeService
    {
        public string GenerateBase64QRCode(string content)
        {
            var qrGenerator = new QRCodeGenerator();
            var qrData = qrGenerator.CreateQrCode(content, QRCodeGenerator.ECCLevel.Q);

            var qrCode = new PngByteQRCode(qrData);
            byte[] qrBytes = qrCode.GetGraphic(20);

            return Convert.ToBase64String(qrBytes);
        }
    }
}
