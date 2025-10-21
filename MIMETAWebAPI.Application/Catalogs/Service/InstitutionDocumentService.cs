using MIMETAWebAPI.Application.Catalogs.DTO;
using MIMETAWebAPI.Application.Catalogs.Interfaces;
using MIMETAWebAPI.Domain.Entities.Catalogs;
using MIMETAWebAPI.Domain.Repository.Catalogs;

namespace MIMETAWebAPI.Application.Catalogs.Service
{
    public class InstitutionDocumentService : IInstitutionDocumentService
    {
        private readonly IInstitutionDocumentRepository _institutionDocumentRepository;

        public InstitutionDocumentService(IInstitutionDocumentRepository institutionDocumentRepository)
        {
            _institutionDocumentRepository = institutionDocumentRepository;
        }

        public async Task<IEnumerable<InstitutionDocumentDto>> GetAllAsync()
        {
            var institutionsDocuments = await _institutionDocumentRepository.GetAllAsync();
            return institutionsDocuments.Select(id => new InstitutionDocumentDto
            {
                InstitutionDocumentId = id.InstitutionDocumentId,
                InstitutionDocumentName = id.InstitutionDocumentName
            });
        }

        public async Task AddAsync(InstitutionDocumentDto institutionDocument)
        {
            var exists = await _institutionDocumentRepository.ExistsByNameAsync(institutionDocument.InstitutionDocumentName);
            if (exists)
                throw new ApplicationException("Ya existe una Institución con ese nombre.");

            var newInstitution = new InstitutionDocument
            {
                InstitutionDocumentName = institutionDocument.InstitutionDocumentName,
            };
            await _institutionDocumentRepository.AddAsync(newInstitution);
        }
    }
}
