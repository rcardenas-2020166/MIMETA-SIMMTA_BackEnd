using System.Data;
using MIMETAWebAPI.Application.Catalogs.DTO;
using MIMETAWebAPI.Application.Catalogs.Interfaces;
using MIMETAWebAPI.Application.Utils;
using MIMETAWebAPI.Domain.Entities.Access;
using MIMETAWebAPI.Domain.Entities.Catalogs;
using MIMETAWebAPI.Domain.Repository.Catalogs;

namespace MIMETAWebAPI.Application.Catalogs.Service
{
    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _roleRepository;

        public RoleService(IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;  
        }

        public async Task<IEnumerable<RoleDto>> GetAllAsync()
        {
            var roles = await _roleRepository.GetAllAsync();

            return roles.Select(r => new RoleDto
            {
                RoleId = r.RoleId,
                RoleName = r.RoleName,
                RoleDescription = r.RoleDescription,
                RoleState = r.RoleState,
                RoleDateCreated = r.RoleDateCreated,
                RoleDateModified = r.RoleDateModified,
                Permissions = r.RoleMenuPermission
                    .Where(p => p.Menu.Module != null)
                    .GroupBy(p => p.Menu.Module.ModuleId)
                    .Select(g => new ModuleDto
                    {
                        ModuleId = g.Key,
                        ModuleName = g.First().Menu.Module.ModuleName,
                        ModuleDescription = g.First().Menu.Module.ModuleDescription,
                        ModuleLabelKey = g.First().Menu.Module.ModuleLabelKey,
                        ModuleIcon = g.First().Menu.Module.ModuleIcon,
                        Menus = g
                            .Where(p => p.Menu.ParentId == null)
                            .GroupBy(p => p.Menu.MenuId)
                            .Select(menuGroup => new MenuDto
                            {
                                MenuId = menuGroup.Key,
                                MenuName = menuGroup.First().Menu.MenuName,
                                MenuDescription = menuGroup.First().Menu.MenuDescription,
                                MenuLabelKey = menuGroup.First().Menu.MenuLabelKey,
                                MenuIcon = menuGroup.First().Menu.MenuIcon,
                                MenuLink = menuGroup.First().Menu.MenuLink,
                                AccessGranted = menuGroup.First().AccessGranted,
                                Submenus = g
                                    .Where(p => p.Menu.ParentId == menuGroup.Key)
                                    .Select(sub => new MenuDto
                                    {
                                        MenuId = sub.Menu.MenuId,
                                        MenuName = sub.Menu.MenuName,
                                        MenuDescription = sub.Menu.MenuDescription,
                                        MenuLabelKey = sub.Menu.MenuLabelKey,
                                        MenuIcon = sub.Menu.MenuIcon,
                                        MenuLink = sub.Menu.MenuLink,
                                        AccessGranted = sub.AccessGranted
                                    }).ToList()
                            }).ToList()
                    }).ToList()
            }).ToList();
        }

        public async Task<IEnumerable<Role>> GetAllActivesAsync()
        {
            return await _roleRepository.GetAllActivesAsync();
        }

        public async Task<EntityCounterUtils> GetCounterRoleStateAsync()
        {
            return await _roleRepository.GetCounterRoleStateAsync();
        }

        public async Task AddAsync(CreateRoleDto role) 
        {
            var newRole = new Role
            {
                RoleName = role.RoleName,
                RoleDescription = role.RoleDescription,
                RoleState = role.RoleState
            };

            var menuPermission = role.MenuIds.Select(menuId => new RoleMenuPermission
            {
                MenuId = menuId,
                AccessGranted = true
            }).ToList();

            await _roleRepository.AddAsync(newRole, menuPermission);
        }

        public async Task DeleteAsync(IEnumerable<long> roleIds) 
        {
            var roles = await _roleRepository.GetByIdsAsync(roleIds);
            if (roles == null || !roles.Any())
                throw new ApplicationException("No se encontraron Roles para Eliminar.");
            await _roleRepository.DeleteRangeAsync(roles);
        }

        public async Task<RoleDto?> GetByIdAsync(long idRole)
        {
            var role = await _roleRepository.GetByIdAsync(idRole);
            if (role == null) return null;

            return new RoleDto
            {
                RoleId = role.RoleId,
                RoleName = role.RoleName,
                RoleDescription = role.RoleDescription,
                RoleState = role.RoleState,
                RoleDateModified = role.RoleDateModified,
                RoleDateCreated = role.RoleDateCreated,
            };
        }

        public async Task UpdateAsync(long roleId, CreateRoleDto roleDto)
        {
            var role = await _roleRepository.GetByIdAsync(roleId);
            if (role == null)
                throw new ApplicationException("No se encontró el Rol para Actualizar.");

            role.RoleName = roleDto.RoleName;
            role.RoleDescription = roleDto.RoleDescription;
            role.RoleState = roleDto.RoleState;

            TimeZoneInfo guatemalaZone = TimeZoneInfo.FindSystemTimeZoneById("Central America Standard Time");
            role.RoleDateModified = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, guatemalaZone);

            var menuPermissions = roleDto.MenuIds.Select(menuId => new RoleMenuPermission
            {
                MenuId = menuId,
                AccessGranted = true
            }).ToList();

            await _roleRepository.UpdateAsync(role, menuPermissions);
        }


    }
}
