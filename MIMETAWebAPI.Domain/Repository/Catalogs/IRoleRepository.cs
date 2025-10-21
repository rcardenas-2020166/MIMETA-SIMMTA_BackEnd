using MIMETAWebAPI.Application.Utils;
using MIMETAWebAPI.Domain.Entities.Access;
using MIMETAWebAPI.Domain.Entities.Catalogs;

namespace MIMETAWebAPI.Domain.Repository.Catalogs
{
    public interface IRoleRepository
    {
        Task<IEnumerable<Role>> GetAllAsync();
        Task<IEnumerable<Role>> GetAllActivesAsync();
        Task<EntityCounterUtils> GetCounterRoleStateAsync();
        Task AddAsync(Role role, IEnumerable<RoleMenuPermission> roleMenuPermission);
        Task<IEnumerable<Role>> GetByIdsAsync(IEnumerable<long> roleIds);
        Task DeleteRangeAsync(IEnumerable<Role> roles);
        Task<Role?> GetByIdAsync(long roleId);
        Task UpdateAsync(Role role, IEnumerable<RoleMenuPermission> roleMenuPermission);
    }
}
