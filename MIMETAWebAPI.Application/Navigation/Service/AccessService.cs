using MIMETAWebAPI.Application.Navigation.DTO;
using MIMETAWebAPI.Application.Navigation.Interface;
using MIMETAWebAPI.Domain.Entities.Navigation;
using MIMETAWebAPI.Domain.Repository.Navigation;

namespace MIMETAWebAPI.Application.Navigation.Service
{
    public class AccessService : IAccessService
    {
        private readonly IAccessRepository _accessRepository;

        public AccessService(IAccessRepository accessRepository)
        {
            _accessRepository = accessRepository;
        }

        public async Task<List<AccessModuleDto>> GetAllModulesWithMenusAsync()
        {
            var modules = await _accessRepository.GetAllModulesWithMenusAsync();

            return modules.Select(module => new AccessModuleDto
            {
                ModuleId = module.ModuleId,
                ModuleName = module.ModuleName,
                ModuleDescription = module.ModuleDescription,
                ModuleLabelKey = module.ModuleLabelKey,
                ModuleIcon = module.ModuleIcon,
                Menus = module.Menus
                    .Where(m => m.ParentId == null)
                    .OrderBy(m => m.MenuSortOrder)
                    .Select(menu => new AccessMenuDto
                    {
                        MenuId = menu.MenuId,
                        MenuName = menu.MenuName,
                        MenuDescription = menu.MenuDescription,
                        MenuLabelKey = menu.MenuLabelKey,
                        MenuIcon = menu.MenuIcon,
                        MenuLink = menu.MenuLink,
                        Submenus = menu.Submenus
                            .OrderBy(sm => sm.MenuSortOrder)
                            .Select(sub => new AccessSubmenuDto
                            {
                                MenuId = sub.MenuId,
                                MenuName = sub.MenuName,
                                MenuDescription = sub.MenuDescription,
                                MenuLabelKey = sub.MenuLabelKey,
                                MenuIcon = sub.MenuIcon,
                                MenuLink = sub.MenuLink
                            }).ToList()
                    }).ToList()
            }).ToList();
        }

        public async Task<List<AccessModuleDto>> GetModulesWithMenusByRoleAsync(int roleId)
        {
            var modules = await _accessRepository.GetModulesWithMenusByRoleAsync(roleId);

            return modules.Select(module => new AccessModuleDto
            {
                ModuleId = module.ModuleId,
                ModuleName = module.ModuleName,
                ModuleDescription = module.ModuleDescription,
                ModuleLabelKey = module.ModuleLabelKey,
                ModuleIcon = module.ModuleIcon,
                Menus = module.Menus
                    .Where(m => m.ParentId == null)
                    .OrderBy(m => m.MenuSortOrder)
                    .Select(menu => new AccessMenuDto
                    {
                        MenuId = menu.MenuId,
                        MenuName = menu.MenuName,
                        MenuDescription = menu.MenuDescription,
                        MenuLabelKey = menu.MenuLabelKey,
                        MenuIcon = menu.MenuIcon,
                        MenuLink = menu.MenuLink,
                        Submenus = menu.Submenus
                            .OrderBy(sm => sm.MenuSortOrder)
                            .Select(sub => new AccessSubmenuDto
                            {
                                MenuId = sub.MenuId,
                                MenuName = sub.MenuName,
                                MenuDescription = sub.MenuDescription,
                                MenuLabelKey = sub.MenuLabelKey,
                                MenuIcon = sub.MenuIcon,
                                MenuLink = sub.MenuLink
                            }).ToList()
                    }).ToList()
            }).ToList();
        }

        public async Task AddAsync(ActionsAccessModuleDto module)
        {
            var exists = await _accessRepository.ExistsByNameAsync(module.ModuleName);
            if (exists)
                throw new ApplicationException("Ya existe un Módulo con ese nombre.");

            var newModule = new Module
            {
                ModuleName = module.ModuleName,
                ModuleDescription = module.ModuleDescription,
                ModuleIcon = module.ModuleIcon,
            };
            await _accessRepository.AddAsync(newModule);
        }

        public async Task UpdateAsync(int moduleId, ActionsAccessModuleDto moduleDto)
        {
            var module = await _accessRepository.GetByIdAsync(moduleId);
            if (module is null)
                throw new ApplicationException("No se encontró el Módulo para Actualizar.");

            var exists = await _accessRepository.ExistsByNameExcludingIdAsync(moduleDto.ModuleName, moduleId);
            if (exists)
                throw new ApplicationException("Ya existe un módulo con ese nombre.");

            module.ModuleName = moduleDto.ModuleName;
            module.ModuleDescription = moduleDto.ModuleDescription;
            module.ModuleIcon = moduleDto.ModuleIcon;

            await _accessRepository.UpdateAsync(module);
        }

        public async Task UpdateModulesOrderAsync(List<UpdateModulesOrderDto> moduleOrders)
        {
            var moduleIds = moduleOrders.Select(x => x.ModuleId).ToList();
            var existingModules = await _accessRepository.GetModulesByIdsAsync(moduleIds);

            if (existingModules.Count != moduleOrders.Count)
            {
                throw new ApplicationException("Algunos módulos no existen");
            }

            foreach (var order in moduleOrders)
            {
                var module = existingModules.FirstOrDefault(m => m.ModuleId == order.ModuleId);
                if (module != null)
                {
                    module.ModuleSortOrder = order.SortOrder;
                }
            }

            await _accessRepository.UpdateModulesAsync(existingModules);
        }

        public async Task DeleteAsync(int moduleId)
        {
            var module = await _accessRepository.GetByIdAsync(moduleId);
            if (module is null)
                throw new ApplicationException("No se encontró el Módulo para Eliminar.");

            await _accessRepository.DeleteAsync(module);
        }

        public async Task AddAsync(ActionsAccessMenuDto menu)
        {
            var exists = await _accessRepository.ExistsByNameMenuAsync(menu.MenuName);
            if (exists)
                throw new ApplicationException("Ya existe un Menú con ese nombre.");

            var newMenu = new Menu
            {
                MenuName = menu.MenuName,
                MenuDescription = menu.MenuDescription,
                MenuIcon = menu.MenuIcon,
                ModuleId = menu.ModuleId,
                ParentId = menu.ParentId
            };
            await _accessRepository.AddAsync(newMenu);
        }

        public async Task UpdateAsync(int menuId, ActionsAccessMenuDto menuDto)
        {
            var menu = await _accessRepository.GetMenuByIdAsync(menuId);
            if (menu is null)
                throw new ApplicationException("No se encontró el Menú para Actualizar.");

            var exists = await _accessRepository.ExistsByNameExcludingIdMenuAsync(menuDto.MenuName, menuId);
            if (exists)
                throw new ApplicationException("Ya existe un Menú con ese nombre.");

            menu.MenuName = menuDto.MenuName;
            menu.MenuDescription = menuDto.MenuDescription;
            menu.MenuIcon = menuDto.MenuIcon;

            await _accessRepository.UpdateAsync(menu);
        }

        public async Task DeleteMenuAsync(int menuId)
        {
            var menu = await _accessRepository.GetMenuByIdAsync(menuId);
            if (menu is null)
                throw new ApplicationException("No se encontró el Módulo para Eliminar.");

            await _accessRepository.DeleteAsync(menu);
        }
    }
}
