using MIMETAWebAPI.Application.Utils;
using MIMETAWebAPI.Domain.Entities.Catalogs;
using MIMETAWebAPI.Domain.Entities.Access;

namespace MIMETAWebAPI.Domain.Repository.Catalogs
{
    public interface IUserRepository
    {
        Task<IEnumerable<User>> GetAllAsync();
        Task<List<User>> GetFilteredAsync(string? username, string? name);
        Task<EntityCounterUtils> GetCounterUserStateAsync();
        Task AddAsync(User user);
        Task UpdateAsync(User user);
        Task DeleteAsync(User user);
        Task<User?> GetByIdAsync(int userId);
        Task<bool> ExistUsername(string username);
        Task<bool> ExistsByNameExcludingIdAsync(string username, int excludedId);
        Task<bool> IsEmployeeCodeUniqueAsync(string employeeCode);
        Task<User?> GetUserLoginAsync(string username, string encryptedPassword);
        Task<(string FullName, string QRCodeContent)?> GetQrCodeUserByIdAsync(int userId);
        Task<List<AuditLogin>> GetAuditLoginByUsernameAsync(string username);
    }
}
