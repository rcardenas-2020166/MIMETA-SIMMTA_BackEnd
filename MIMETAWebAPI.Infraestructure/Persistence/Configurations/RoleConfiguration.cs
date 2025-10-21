using Microsoft.EntityFrameworkCore;
using MIMETAWebAPI.Domain.Entities.Catalogs;

namespace MIMETAWebAPI.Infraestructure.Persistence.Configurations
{
    public class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Role> entity)
        {
            entity.ToTable("Role");
            entity.HasKey(r => r.RoleId);
            entity.Property(r => r.RoleId).HasColumnName("RoleId");
            entity.Property(r => r.RoleName).HasColumnName("RoleName").HasMaxLength(50).IsRequired();
            entity.Property(r => r.RoleDescription).HasColumnName("RoleDescription").HasMaxLength(100);
            entity.Property(r => r.RoleState).HasColumnName("RoleState").HasMaxLength(1).IsRequired();
            entity.Property(u => u.RoleDateCreated).HasColumnName("RoleDateCreated").HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(u => u.RoleDateModified).HasColumnName("RoleDateModified");
        }
    }
}
