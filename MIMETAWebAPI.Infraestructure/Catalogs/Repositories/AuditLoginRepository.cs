using Microsoft.EntityFrameworkCore;
using MIMETAWebAPI.Domain.Entities.Access;
using MIMETAWebAPI.Domain.Entities.Catalogs;
using MIMETAWebAPI.Domain.Entities.Navigation;
using MIMETAWebAPI.Domain.Repository.Navigation;
using MIMETAWebAPI.Infraestructure.Persistence;

namespace MIMETAWebAPI.Infraestructure.Catalogs.Repositories
{
    public class AuditLoginRepository : IAuditLoginRepository
    {
        private readonly AppDbContext _appDbContext;

        public AuditLoginRepository(AppDbContext context)
        {
            _appDbContext = context;
        }

        public async Task AddAsync(AuditLogin auditLogin)
        {
            _appDbContext.AuditLogin.Add(auditLogin);
            await _appDbContext.SaveChangesAsync();
        }
    }
}
