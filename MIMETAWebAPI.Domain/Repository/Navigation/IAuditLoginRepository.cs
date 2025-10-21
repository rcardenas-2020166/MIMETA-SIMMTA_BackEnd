using MIMETAWebAPI.Domain.Entities.Access;

namespace MIMETAWebAPI.Domain.Repository.Navigation
{
    public interface IAuditLoginRepository
    {
        Task AddAsync(AuditLogin auditLogin);
    }
}
