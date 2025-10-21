using Microsoft.EntityFrameworkCore;
using MIMETAWebAPI.Domain.Entities.Catalogs;
using MIMETAWebAPI.Domain.Repository.Catalogs;
using MIMETAWebAPI.Infraestructure.Persistence;

namespace MIMETAWebAPI.Infraestructure.Catalogs.Repositories
{
    public class InstitutionDocumentRepository : IInstitutionDocumentRepository
    {
        private readonly AppDbContext _appDbContext;

        public InstitutionDocumentRepository(AppDbContext context)
        {
            _appDbContext = context;
        }

        public async Task<IEnumerable<InstitutionDocument>> GetAllAsync()
        {
            return await _appDbContext.InstitutionDocument.ToListAsync();
        }

        public async Task AddAsync(InstitutionDocument institutionDocument)
        {
            _appDbContext.InstitutionDocument.Add(institutionDocument);
            await _appDbContext.SaveChangesAsync();
        }

        public async Task<bool> ExistsByNameAsync(string institutionDocumentName)
        {
            return await _appDbContext.InstitutionDocument
                .AnyAsync(b => b.InstitutionDocumentName.ToLower() == institutionDocumentName.ToLower());
        }

    }

}
