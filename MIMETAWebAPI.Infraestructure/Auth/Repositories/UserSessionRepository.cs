using Microsoft.EntityFrameworkCore;
using MIMETAWebAPI.Domain.Entities.Auth;
using MIMETAWebAPI.Domain.Repository.Auth;
using MIMETAWebAPI.Infraestructure.Persistence;

namespace MIMETAWebAPI.Infraestructure.Auth.Repositories
{
    public class UserSessionRepository : IUserSessionRepository
    {
        private readonly AppDbContext _context;

        public UserSessionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task InvalidateUserSessionsAsync(int userId)
        {
            var activeSessions = await _context.UserSessions
                .Where(s => s.UserId == userId && s.IsActive)
                .ToListAsync();

            foreach (var session in activeSessions)
            {
                session.IsActive = false;
            }

            await _context.SaveChangesAsync();
        }

        public async Task AddSessionAsync(UserSession session)
        {
            _context.UserSessions.Add(session);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> IsSessionActiveAsync(string sessionId)
        {
            var session = await _context.UserSessions
                .FirstOrDefaultAsync(s => s.SessionId == sessionId && s.IsActive);

            if (session == null) return false;

            if (session.ExpiresAt < DateTime.UtcNow)
            {
                session.IsActive = false;
                await _context.SaveChangesAsync();
                return false;
            }

            return true;
        }

        public async Task DeactivateSessionAsync(string sessionId)
        {
            var session = await _context.UserSessions
                .FirstOrDefaultAsync(s => s.SessionId == sessionId);

            if (session != null)
            {
                session.IsActive = false;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<UserSession> GetSessionByIdAsync(string sessionId)
        {
            return await _context.UserSessions
                .FirstOrDefaultAsync(s => s.SessionId == sessionId);
        }

        public async Task<List<UserSession>> GetActiveSessionsByUserIdAsync(int userId)
        {
            return await _context.UserSessions
                .Where(s => s.UserId == userId && s.IsActive)
                .ToListAsync();
        }

        public async Task CleanExpiredSessionsAsync()
        {
            var expiredSessions = await _context.UserSessions
                .Where(s => s.ExpiresAt < DateTime.UtcNow && s.IsActive)
                .ToListAsync();

            foreach (var session in expiredSessions)
            {
                session.IsActive = false;
            }

            await _context.SaveChangesAsync();
        }
    }
}
