using MIMETAWebAPI.Application.Catalogs.DTO;
using MIMETAWebAPI.Application.Navigation.DTO;

namespace MIMETAWebAPI.Application.Navigation.Interface
{
    public interface IAccessService
    {
        Task<List<AccessModuleDto>> GetAllModulesWithMenusAsync();
        Task<List<AccessModuleDto>> GetModulesWithMenusByRoleAsync(int roleId);
        Task AddAsync(ActionsAccessModuleDto moduleDto);
        Task UpdateAsync(int moduleId, ActionsAccessModuleDto moduleDto);
        Task UpdateModulesOrderAsync(List<UpdateModulesOrderDto> moduleOrders);
        Task DeleteAsync(int moduleId);
        Task AddAsync(ActionsAccessMenuDto menuDto);
        Task UpdateAsync(int menuId, ActionsAccessMenuDto menuDto);
        Task DeleteMenuAsync(int menuId);
    }
}
