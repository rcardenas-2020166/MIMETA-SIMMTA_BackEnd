using Microsoft.EntityFrameworkCore;
using MIMETAWebAPI.Domain.Entities.Access;
using MIMETAWebAPI.Domain.Entities.Catalogs;
using MIMETAWebAPI.Domain.Entities.Navigation;
using MIMETAWebAPI.Domain.Entities.Auth;
using MIMETAWebAPI.Domain.Entities.CreditInversion.Customer;
using MIMETAWebAPI.Domain.Entities.CreditInversion;

namespace MIMETAWebAPI.Infraestructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<AuditLogin> AuditLogin => Set<AuditLogin>();
        public DbSet<Agency> Agency => Set<Agency>();
        public DbSet<AgencyBankAccount> AgencyBankAccount => Set<AgencyBankAccount>();
        public DbSet<Bank> Bank => Set<Bank>();
        public DbSet<Company> Company => Set<Company>();
        public DbSet<Customer> Customer => Set<Customer>();
        public DbSet<CustomerIdentification> CustomerIdentification => Set<CustomerIdentification>();
        public DbSet<CustomerResidence> CustomerResidence => Set<CustomerResidence>();
        public DbSet<InstitutionDocument> InstitutionDocument => Set<InstitutionDocument>();
        public DbSet<Menu> Menu => Set<Menu>();
        public DbSet<Module> Module => Set<Module>();
        public DbSet<Role> Role => Set<Role>();
        public DbSet<RoleMenuPermission> RoleMenuPermission => Set<RoleMenuPermission>();
        public DbSet<User> User => Set<User>();
        public DbSet<UserSession> UserSessions => Set<UserSession>();
        public DbSet<Product> Product => Set<Product>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}
