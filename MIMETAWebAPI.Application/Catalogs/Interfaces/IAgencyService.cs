using MIMETAWebAPI.Application.Catalogs.DTO;
using MIMETAWebAPI.Domain.Entities.Catalogs;

namespace MIMETAWebAPI.Application.Catalogs.Interfaces
{
    public interface IAgencyService
    {
        Task<IEnumerable<AgencyDto>> GetAllAsync();
        Task<AgencyCreationResult> AddAsync(CreateAgencyRequest request);
        Task DeleteAsync(IEnumerable<int> agenciesIds);
        Task<IEnumerable<Agency>> GetAllActivesAsync();
    }
}
