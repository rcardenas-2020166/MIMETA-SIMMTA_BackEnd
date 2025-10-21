using Microsoft.EntityFrameworkCore;
using MIMETAWebAPI.Domain.Entities.Access;

namespace MIMETAWebAPI.Infraestructure.Persistence.Configurations
{
    public class AuditLoginConfiguration : IEntityTypeConfiguration<AuditLogin>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<AuditLogin> entity)
        {
            entity.ToTable("AuditLogin");

            entity.HasKey(a => a.IdAuditLogin);

            entity.Property(a => a.IdAuditLogin)
                .HasColumnName("IdAuditLogin");

            entity.Property(a => a.Username)
                .HasColumnName("Username")
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(a => a.PasswordEntered)
                .HasColumnName("PasswordEntered")
                .HasMaxLength(255)
                .IsRequired();

            entity.Property(a => a.IPLogin)
                .HasColumnName("IPLogin")
                .HasMaxLength(45)
                .IsRequired();

            entity.Property(a => a.Country)
                .HasColumnName("Country")
                .HasMaxLength(100);

            entity.Property(a => a.CountryCode)
                .HasColumnName("CountryCode")
                .HasMaxLength(10);

            entity.Property(a => a.City)
                .HasColumnName("City")
                .HasMaxLength(100);

            entity.Property(a => a.Latitude)
                .HasColumnName("Latitude")
                .HasMaxLength(20);

            entity.Property(a => a.Longitude)
                .HasColumnName("Longitude")
                .HasMaxLength(20);

            entity.Property(a => a.DeviceLogin)
                .HasColumnName("DeviceLogin")
                .HasMaxLength(200);

            entity.Property(a => a.LoginStatus)
                .HasColumnName("LoginStatus")
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(a => a.LoginDate)
                .HasColumnName("LoginDate")
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .IsRequired();
        }
    }
}
