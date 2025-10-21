using Microsoft.EntityFrameworkCore;
using MIMETAWebAPI.Domain.Entities.Navigation;
using MIMETAWebAPI.Domain.Repository.Navigation;
using MIMETAWebAPI.Infraestructure.Persistence;

namespace MIMETAWebAPI.Infraestructure.Catalogs.Repositories
{
    public class AccessRepository : IAccessRepository
    {
        private readonly AppDbContext _appDbContext;

        public AccessRepository(AppDbContext context)
        {
            _appDbContext = context;
        }

        public async Task<List<Module>> GetAllModulesWithMenusAsync()
        {
            return await _appDbContext.Module
                .Include(m => m.Menus.Where(menu => menu.ParentId == null))
                    .ThenInclude(menu => menu.Submenus)
                .OrderBy(m => m.ModuleSortOrder)
                .ToListAsync();
        }

        public async Task<List<Module>> GetModulesWithMenusByRoleAsync(int roleId)
        {
            return await _appDbContext.Module
                .Where(m => m.Menus.Any(menu =>
                    menu.ParentId == null &&
                    menu.RoleMenuPermission.Any(rmp => rmp.RoleId == roleId && rmp.AccessGranted)))
                .Select(m => new Module
                {
                    ModuleId = m.ModuleId,
                    ModuleName = m.ModuleName,
                    ModuleDescription = m.ModuleDescription,
                    ModuleLabelKey = m.ModuleLabelKey,
                    ModuleIcon = m.ModuleIcon,
                    ModuleSortOrder = m.ModuleSortOrder,
                    Menus = m.Menus
                        .Where(menu =>
                            menu.ParentId == null &&
                            menu.RoleMenuPermission.Any(rmp => rmp.RoleId == roleId && rmp.AccessGranted))
                        .Select(menu => new Menu
                        {
                            MenuId = menu.MenuId,
                            MenuName = menu.MenuName,
                            MenuDescription = menu.MenuDescription,
                            MenuLabelKey = menu.MenuLabelKey,
                            MenuIcon = menu.MenuIcon,
                            MenuLink = menu.MenuLink,
                            MenuSortOrder = menu.MenuSortOrder,
                            Submenus = menu.Submenus
                                .Where(sub =>
                                    sub.RoleMenuPermission.Any(rmp => rmp.RoleId == roleId && rmp.AccessGranted))
                                .Select(sub => new Menu
                                {
                                    MenuId = sub.MenuId,
                                    MenuName = sub.MenuName,
                                    MenuDescription = sub.MenuDescription,
                                    MenuLabelKey = sub.MenuLabelKey,
                                    MenuIcon = sub.MenuIcon,
                                    MenuLink = sub.MenuLink,
                                    MenuSortOrder = sub.MenuSortOrder,
                                    ParentId = sub.ParentId
                                })
                                .ToList()
                        })
                        .ToList()
                })
                .OrderBy(m => m.ModuleSortOrder)
                .ToListAsync();
        }

        public async Task<List<Module>> GetModulesWithByRoleAsync(int roleId)
        {
            return await _appDbContext.Module
                .Where(m => m.Menus.Any(menu =>
                    menu.ParentId == null &&
                    menu.RoleMenuPermission.Any(rmp => rmp.RoleId == roleId && rmp.AccessGranted)))
                .Select(m => new Module
                {
                    ModuleId = m.ModuleId,
                    ModuleName = m.ModuleName,
                    ModuleDescription = m.ModuleDescription,
                    ModuleLabelKey = m.ModuleLabelKey,
                    ModuleIcon = m.ModuleIcon,
                    ModuleSortOrder = m.ModuleSortOrder,
                    Menus = m.Menus
                        .Where(menu =>
                            menu.ParentId == null &&
                            menu.RoleMenuPermission.Any(rmp => rmp.RoleId == roleId && rmp.AccessGranted))
                        .Select(menu => new Menu
                        {
                            MenuId = menu.MenuId,
                            MenuName = menu.MenuName,
                            MenuDescription = menu.MenuDescription,
                            MenuLabelKey = menu.MenuLabelKey,
                            MenuIcon = menu.MenuIcon,
                            MenuLink = menu.MenuLink,
                            MenuSortOrder = menu.MenuSortOrder,
                            Submenus = new List<Menu>()
                        })
                        .ToList()
                })
                .ToListAsync();
        }

        public async Task<bool> ExistsByNameAsync(string moduleName)
        {
            return await _appDbContext.Module
                .AnyAsync(b => b.ModuleName.ToLower() == moduleName.ToLower());
        }

        public async Task AddAsync(Module module)
        {
            var lastSortOrder = await _appDbContext.Module
                .MaxAsync(m => (int?)m.ModuleSortOrder) ?? 0;

            module.ModuleSortOrder = lastSortOrder + 1;

            _appDbContext.Module.Add(module);
            await _appDbContext.SaveChangesAsync();
        }

        public async Task<Module?> GetByIdAsync(int moduleId)
        {
            return await _appDbContext.Module.FindAsync(moduleId);
        }

        public async Task UpdateAsync(Module module)
        {
            _appDbContext.Module.Update(module);
            await _appDbContext.SaveChangesAsync();
        }

        public async Task<bool> ExistsByNameExcludingIdAsync(string moduleName, int excludedId)
        {
            return await _appDbContext.Module
                .AnyAsync(b => b.ModuleName.ToLower() == moduleName.ToLower() && b.ModuleId != excludedId);
        }

        public async Task<List<Module>> GetModulesByIdsAsync(List<int> moduleIds)
        {
            return await _appDbContext.Module
                .Where(m => moduleIds.Contains(m.ModuleId))
                .ToListAsync();
        }

        public async Task UpdateModulesAsync(List<Module> modules)
        {
            _appDbContext.Module.UpdateRange(modules);
            await _appDbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(Module module)
        {
            _appDbContext.Module.Remove(module);
            await _appDbContext.SaveChangesAsync();
        }


        public async Task<bool> ExistsByNameMenuAsync(string menuName)
        {
            return await _appDbContext.Menu
                .AnyAsync(b => b.MenuName.ToLower() == menuName.ToLower());
        }

        public async Task AddAsync(Menu menu)
        {
            var lastSortOrder = await _appDbContext.Menu
                .MaxAsync(m => (int?)m.MenuSortOrder) ?? 0;

            menu.MenuSortOrder = lastSortOrder + 1;

            _appDbContext.Menu.Add(menu);
            await _appDbContext.SaveChangesAsync();
        }

        public async Task<Menu?> GetMenuByIdAsync(int menuId)
        {
            return await _appDbContext.Menu.FindAsync(menuId);
        }

        public async Task UpdateAsync(Menu menu)
        {
            _appDbContext.Menu.Update(menu);
            await _appDbContext.SaveChangesAsync();
        }

        public async Task<bool> ExistsByNameExcludingIdMenuAsync(string menuName, int excludedId)
        {
            return await _appDbContext.Menu
                .AnyAsync(b => b.MenuName.ToLower() == menuName.ToLower() && b.MenuId != excludedId);
        }

        public async Task DeleteAsync(Menu menu)
        {
            _appDbContext.Menu.Remove(menu);
            await _appDbContext.SaveChangesAsync();
        }
    }
}
