using MIMETAWebAPI.Domain.Entities.Auth;

namespace MIMETAWebAPI.Application.Auth.Interface
{
    public interface IUserSessionService
    {
        Task InvalidateUserSessionsAsync(int userId);
        Task AddSessionAsync(UserSession session);
        Task<bool> IsSessionActiveAsync(string sessionId);
        Task DeactivateSessionAsync(string sessionId);
        Task<UserSession> GetSessionByIdAsync(string sessionId);
        Task<List<UserSession>> GetActiveSessionsByUserIdAsync(int userId);
        Task CleanExpiredSessionsAsync();
        string HashToken(string token);
    }
}
