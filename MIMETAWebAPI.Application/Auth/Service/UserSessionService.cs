using MIMETAWebAPI.Application.Auth.Interface;
using MIMETAWebAPI.Domain.Entities.Auth;
using MIMETAWebAPI.Domain.Repository.Auth;
using System.Security.Cryptography;
using System.Text;

namespace MIMETAWebAPI.Application.Auth.Service
{
    public class UserSessionService : IUserSessionService
    {
        private readonly IUserSessionRepository _userSessionRepository;

        public UserSessionService(IUserSessionRepository userSessionRepository)
        {
            _userSessionRepository = userSessionRepository;
        }

        public async Task InvalidateUserSessionsAsync(int userId)
        {
            await _userSessionRepository.InvalidateUserSessionsAsync(userId);
        }

        public async Task AddSessionAsync(UserSession session)
        {
            await _userSessionRepository.AddSessionAsync(session);
        }

        public async Task<bool> IsSessionActiveAsync(string sessionId)
        {
            return await _userSessionRepository.IsSessionActiveAsync(sessionId);
        }

        public async Task DeactivateSessionAsync(string sessionId)
        {
            await _userSessionRepository.DeactivateSessionAsync(sessionId);
        }

        public async Task<UserSession> GetSessionByIdAsync(string sessionId)
        {
            return await _userSessionRepository.GetSessionByIdAsync(sessionId);
        }

        public async Task<List<UserSession>> GetActiveSessionsByUserIdAsync(int userId)
        {
            return await _userSessionRepository.GetActiveSessionsByUserIdAsync(userId);
        }

        public async Task CleanExpiredSessionsAsync()
        {
            await _userSessionRepository.CleanExpiredSessionsAsync();
        }

        public string HashToken(string token)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(token));
                return Convert.ToBase64String(hashedBytes);
            }
        }
    }
}
