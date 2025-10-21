using Microsoft.EntityFrameworkCore;
using MIMETAWebAPI.Application.Utils;
using MIMETAWebAPI.Domain.Entities.Access;
using MIMETAWebAPI.Domain.Entities.Catalogs;
using MIMETAWebAPI.Domain.Repository.Catalogs;
using MIMETAWebAPI.Infraestructure.Persistence;

namespace MIMETAWebAPI.Infraestructure.Catalogs.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly AppDbContext _appDbContext;

        public RoleRepository(AppDbContext context)
        {
            _appDbContext = context;
        }

        public async Task<IEnumerable<Role>> GetAllAsync()
        {
            return await _appDbContext.Role
                .Include(r => r.RoleMenuPermission)
                    .ThenInclude(rmp => rmp.Menu)
                        .ThenInclude(m => m.Module)
                .Include(r => r.RoleMenuPermission)
                    .ThenInclude(rmp => rmp.Menu)
                        .ThenInclude(m => m.Submenus)
                .ToListAsync();
        }

        public async Task<IEnumerable<Role>> GetAllActivesAsync()
        {
            return await _appDbContext.Role
                .Where(a => a.RoleState == 'A')
                .ToListAsync();
        }

        public async Task<EntityCounterUtils> GetCounterRoleStateAsync()
        {
            var roles = await _appDbContext.Role.ToListAsync();

            return new EntityCounterUtils
            {
                Actives = roles.Count(r => r.RoleState == 'A'),
                Inactives = roles.Count(r => r.RoleState == 'I')
            };
        }

        public async Task AddAsync(Role role, IEnumerable<RoleMenuPermission> roleMenuPermission)
        {
            var exists = await _appDbContext.Role.AnyAsync(r => r.RoleName == role.RoleName);
            if (exists)
                throw new ApplicationException("Ya existe un rol con ese nombre.");

            var menuIds = roleMenuPermission.Select(p => p.MenuId).ToList();
            var validMenuIds = await _appDbContext.Menu
                .Where(m => menuIds.Contains(m.MenuId))
                .Select(m => m.MenuId)
                .ToListAsync();

            var invalidIds = menuIds.Except(validMenuIds).ToList();
            if (invalidIds.Any())
                throw new ApplicationException($"Los siguientes MenuId no existen: {string.Join(", ", invalidIds)}");

            using var transaction = await _appDbContext.Database.BeginTransactionAsync();

            try
            {
                _appDbContext.Role.Add(role);
                await _appDbContext.SaveChangesAsync();

                foreach (var p in roleMenuPermission)
                {
                    p.RoleId = role.RoleId;
                }

                await _appDbContext.RoleMenuPermission.AddRangeAsync(roleMenuPermission);
                await _appDbContext.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<IEnumerable<Role>> GetByIdsAsync(IEnumerable<long> roleIds)
        {
            return await _appDbContext.Role
                .Where(r => roleIds.Contains(r.RoleId))
                .ToListAsync();
        }

        public async Task DeleteRangeAsync(IEnumerable<Role> roles)
        {
            _appDbContext.Role.RemoveRange(roles);
            foreach (var role in roles) 
            {
                role.RoleState = 'I';
                _appDbContext.Role.Update(role);
            }
            await _appDbContext.SaveChangesAsync();
        }

        public async Task<Role?> GetByIdAsync(long roleId)
        {
            return await _appDbContext.Role.FindAsync((int)roleId);
        }

        public async Task UpdateAsync(Role role, IEnumerable<RoleMenuPermission> newPermissions)
        {
            var exists = await _appDbContext.Role
                .AnyAsync(r => r.RoleName == role.RoleName && r.RoleId != role.RoleId);

            if (exists)
                throw new ApplicationException("Ya existe un rol con ese nombre.");

            var menuIds = newPermissions.Select(p => p.MenuId).ToList();
            var validMenuIds = await _appDbContext.Menu
                .Where(m => menuIds.Contains(m.MenuId))
                .Select(m => m.MenuId)
                .ToListAsync();

            var invalidIds = menuIds.Except(validMenuIds).ToList();
            if (invalidIds.Any())
                throw new ApplicationException($"Los siguientes MenuId no existen: {string.Join(", ", invalidIds)}");

            using var transaction = await _appDbContext.Database.BeginTransactionAsync();

            try
            {
                _appDbContext.Role.Update(role);
                await _appDbContext.SaveChangesAsync();

                var existingPermissions = _appDbContext.RoleMenuPermission
                    .Where(p => p.RoleId == role.RoleId);

                _appDbContext.RoleMenuPermission.RemoveRange(existingPermissions);
                await _appDbContext.SaveChangesAsync();

                foreach (var p in newPermissions)
                {
                    p.RoleId = role.RoleId;
                }

                await _appDbContext.RoleMenuPermission.AddRangeAsync(newPermissions);
                await _appDbContext.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }


    }
}
