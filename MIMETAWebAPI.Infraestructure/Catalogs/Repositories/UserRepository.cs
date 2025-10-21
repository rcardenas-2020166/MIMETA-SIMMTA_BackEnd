using Microsoft.EntityFrameworkCore;
using MIMETAWebAPI.Application.Catalogs.DTO;
using MIMETAWebAPI.Application.Utils;
using MIMETAWebAPI.Domain.Entities.Catalogs;
using MIMETAWebAPI.Domain.Entities.Access;
using MIMETAWebAPI.Domain.Repository.Catalogs;
using MIMETAWebAPI.Infraestructure.Persistence;

namespace MIMETAWebAPI.Infraestructure.Catalogs.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _appDbContext;

        public UserRepository(AppDbContext context)
        {
            _appDbContext = context;
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            return await _appDbContext.User
                .Include(u => u.Role)
                .Include(u => u.Agency)
                .ToListAsync();
        }

        public async Task<List<User>> GetFilteredAsync(string? username, string? name)
        {
            var query = _appDbContext.User
                .Include(u => u.Role)
                .Include(u => u.Agency)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(username))
            {
                query = query.Where(u => u.Username.ToUpper().Contains(username.ToUpper()));
            }

            if (!string.IsNullOrWhiteSpace(name))
            {
                query = query.Where(u => u.FullName.ToUpper().Contains(name.ToUpper()));
            }

            return await query.ToListAsync();
        }

        public async Task<EntityCounterUtils> GetCounterUserStateAsync()
        {
            var roles = await _appDbContext.User.ToListAsync();

            return new EntityCounterUtils
            {
                Actives = roles.Count(r => r.State == 'A'),
                Inactives = roles.Count(r => r.State == 'I')
            };
        }

        public async Task AddAsync(User user)
        {
            _appDbContext.User.Add(user);
            await _appDbContext.SaveChangesAsync();
        }

        public async Task<bool> ExistUsername(string username) =>
            await _appDbContext.User.AnyAsync(user => user.Username == username);

        public async Task UpdateAsync(User user)
        {
            _appDbContext.User.Update(user);
            await _appDbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(User user)
        {
            user.State = 'I';
            _appDbContext.User.Update(user);
            await _appDbContext.SaveChangesAsync();
        }

        public async Task<User?> GetByIdAsync(int userId)
        {
            return await _appDbContext.User.FindAsync(userId);
        }

        public async Task<bool> ExistsByNameAsync(string userName)
        {
            return await _appDbContext.User
                .AnyAsync(b => b.Username.ToUpper() == userName.ToUpper());
        }

        public async Task<bool> ExistsByNameExcludingIdAsync(string username, int excludedId)
        {
            return await _appDbContext.User
                .AnyAsync(b => b.Username.ToUpper() == username.ToUpper() && b.UserId != excludedId);
        }

        public async Task<bool> IsEmployeeCodeUniqueAsync(string employeeCode)
        {
            return !await _appDbContext.User
                .AnyAsync(u => u.EmployeeCode == employeeCode);
        }

        public async Task<User?> GetUserLoginAsync(string username, string encryptedPassword)
        {
            return await _appDbContext.User
                .Include(u => u.Agency)
                    .ThenInclude(a => a.Company)
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Username == username.ToUpper() && u.PasswordHash == encryptedPassword);
        }

        public async Task<(string FullName, string QRCodeContent)?> GetQrCodeUserByIdAsync(int userId)
        {
            var result = await _appDbContext.User
                .Where(u => u.UserId == userId && !string.IsNullOrEmpty(u.QRCodeContent))
                .Select(u => new
                {
                    u.FullName,
                    u.QRCodeContent
                })
                .FirstOrDefaultAsync();

            if (result == null) return null;

            return (result.FullName, result.QRCodeContent);
        }

        public async Task<List<AuditLogin>> GetAuditLoginByUsernameAsync(string username)
        {
            return await _appDbContext.AuditLogin
                .Where(a => a.Username == username.ToUpper())
                .OrderByDescending(a => a.LoginDate)
                .ToListAsync();
        }

    }
}
