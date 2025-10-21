using MIMETAWebAPI.Domain.Entities.Catalogs;

namespace MIMETAWebAPI.Domain.Repository.Catalogs
{
    public interface IInstitutionDocumentRepository
    {
        Task<IEnumerable<InstitutionDocument>> GetAllAsync();
        Task AddAsync(InstitutionDocument institutionDocument);
        Task<bool> ExistsByNameAsync(string institutionDocumentName);
    }
}
