using MIMETAWebAPI.Application.Auth.DTO;

namespace MIMETAWebAPI.Application.Auth.Interface
{
    public interface IAuthService
    {
        Task<LoginResponseDto> LoginAsync(LoginRequestDto dto);
    }
}

