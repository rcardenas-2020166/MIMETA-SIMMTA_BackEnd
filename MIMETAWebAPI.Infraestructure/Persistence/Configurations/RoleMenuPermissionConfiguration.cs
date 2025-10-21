using Microsoft.EntityFrameworkCore;
using MIMETAWebAPI.Domain.Entities.Access;

namespace MIMETAWebAPI.Infraestructure.Persistence.Configurations
{
    public class RoleMenuPermissionConfiguration : IEntityTypeConfiguration<RoleMenuPermission>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<RoleMenuPermission> entity)
        {
            entity.ToTable("RoleMenuPermission");

            entity.HasKey(e => e.RoleMenuPermissionId);

            entity.Property(e => e.RoleMenuPermissionId)
                .HasColumnName("RoleMenuPermissionId");

            entity.Property(e => e.RoleId)
                .HasColumnName("RoleId")
                .IsRequired();

            entity.Property(e => e.MenuId)
                .HasColumnName("MenuId")
                .IsRequired();

            entity.Property(e => e.AccessGranted)
                .HasColumnName("AccessGranted")
                .IsRequired();

            entity.Property(e => e.DateGranted)
                .HasColumnName("DateGranted")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(e => e.Role)
                    .WithMany(r => r.RoleMenuPermission)
                    .HasForeignKey(e => e.RoleId)
                    .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Menu)
                .WithMany(m => m.RoleMenuPermission)
                .HasForeignKey(e => e.MenuId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
