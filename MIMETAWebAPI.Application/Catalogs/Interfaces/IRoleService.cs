using MIMETAWebAPI.Application.Catalogs.DTO;
using MIMETAWebAPI.Application.Utils;
using MIMETAWebAPI.Domain.Entities.Catalogs;

namespace MIMETAWebAPI.Application.Catalogs.Interfaces
{
    public interface IRoleService
    {
        Task<IEnumerable<RoleDto>> GetAllAsync();
        Task<IEnumerable<Role>> GetAllActivesAsync();

        Task AddAsync(CreateRoleDto roleDto);
        Task<EntityCounterUtils> GetCounterRoleStateAsync();
        Task DeleteAsync(IEnumerable<long> roleIds);
        Task<RoleDto?> GetByIdAsync(long roleId);
        Task UpdateAsync(long roleId, CreateRoleDto roleDto);
    }
}
