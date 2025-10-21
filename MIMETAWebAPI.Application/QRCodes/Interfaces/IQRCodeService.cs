namespace MIMETAWebAPI.Application.QRCodes.Interfaces
{
    public interface IQRCodeService
    {
        string GenerateBase64QRCode(string content);
    }
}
