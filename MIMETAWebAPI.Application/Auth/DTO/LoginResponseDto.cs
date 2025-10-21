namespace MIMETAWebAPI.Application.Auth.DTO
{
    public class LoginResponseDto
    {
        public string Token { get; set; }
        public DateTime Expiration { get; set; }
    }
} 