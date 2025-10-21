using MIMETAWebAPI.Application.Catalogs.DTO;

namespace MIMETAWebAPI.Application.Catalogs.Interfaces
{
    public interface IInstitutionDocumentService
    {
        Task<IEnumerable<InstitutionDocumentDto>> GetAllAsync();
        Task AddAsync(InstitutionDocumentDto institutionDocumentDto);
    }
}
