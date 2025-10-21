using MIMETAWebAPI.Domain.Entities.Catalogs;
using MIMETAWebAPI.Domain.Entities.Navigation;

namespace MIMETAWebAPI.Domain.Repository.Navigation
{
    public interface IAccessRepository
    {
        Task<List<Module>> GetAllModulesWithMenusAsync();
        Task<List<Module>> GetModulesWithMenusByRoleAsync(int roleId);
        Task AddAsync(Module module);
        Task<bool> ExistsByNameAsync(string moduleName);
        Task<Module?> GetByIdAsync(int moduleId);
        Task UpdateAsync(Module module);
        Task<bool> ExistsByNameExcludingIdAsync(string moduleName, int excludedModuleId);
        Task<List<Module>> GetModulesByIdsAsync(List<int> moduleIds);
        Task UpdateModulesAsync(List<Module> modules);
        Task DeleteAsync(Module module);

        Task<bool> ExistsByNameMenuAsync(string menuName);
        Task AddAsync(Menu menu);
        Task<Menu?> GetMenuByIdAsync(int menuId);
        Task UpdateAsync(Menu menu);
        Task<bool> ExistsByNameExcludingIdMenuAsync(string menuName, int excludedMenuId);
        Task DeleteAsync(Menu menu);
    }
}
