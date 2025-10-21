using MIMETAWebAPI.Application.Catalogs.DTO;
using MIMETAWebAPI.Application.Utils;
using MIMETAWebAPI.Domain.Entities.Catalogs;

namespace MIMETAWebAPI.Application.Catalogs.Interfaces
{
    public interface IUserService
    {
        Task<IEnumerable<User>> GetAllAsync();
        Task<List<User>> GetFilteredAsync(UserFilterDto filterDto);
        Task<EntityCounterUtils> GetCounterUserStateAsync();
        Task CreateUser(UserDto userDto);
        Task UpdateAsync(int idUser, UserDto userDto);
        Task DeleteUser(int userId);
        Task<DocumentUserDto> GetQrCodeUserByIdAsync(int idUser);
        Task<List<AuditLoginDto>> GetAuditLoginByUsernameAsync(string username);
        Task ChangePasswordAsync(ChangePasswordDto changePasswordDto);
    }
}
