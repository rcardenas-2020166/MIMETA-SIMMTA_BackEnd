using MIMETAWebAPI.Domain.Entities.Auth;

namespace MIMETAWebAPI.Domain.Repository.Auth
{
    public interface IUserSessionRepository
    {
        Task InvalidateUserSessionsAsync(int userId);
        Task AddSessionAsync(UserSession session);
        Task<bool> IsSessionActiveAsync(string sessionId);
        Task DeactivateSessionAsync(string sessionId);
        Task<UserSession> GetSessionByIdAsync(string sessionId);
        Task<List<UserSession>> GetActiveSessionsByUserIdAsync(int userId);
        Task CleanExpiredSessionsAsync();
    }
}
