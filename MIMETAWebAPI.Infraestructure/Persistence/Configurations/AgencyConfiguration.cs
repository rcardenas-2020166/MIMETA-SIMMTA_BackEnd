using Microsoft.EntityFrameworkCore;
using MIMETAWebAPI.Domain.Entities.Catalogs;

namespace MIMETAWebAPI.Infraestructure.Persistence.Configurations
{
    public class AgencyConfiguration : IEntityTypeConfiguration<Agency>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Agency> entity)
        {
            entity.ToTable("Agency");

            entity.HasKey(e => e.AgencyId);

            entity.Property(e => e.AgencyId).HasColumnName("AgencyId");

            entity.Property(e => e.AgencyCode)
                .HasColumnName("AgencyCode")
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(e => e.AgencyName)
                .HasColumnName("AgencyName")
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.AgencyPhone)
                .HasColumnName("AgencyPhone")
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(e => e.AgencyWhatsapp)
                .HasColumnName("AgencyWhatsapp")
                .HasMaxLength(20);

            entity.Property(e => e.AgencyEmail)
                .HasColumnName("AgencyEmail")
                .HasMaxLength(100);

            entity.Property(e => e.AgencyAddress)
                .HasColumnName("AgencyAddress")
                .HasMaxLength(200);

            entity.Property(e => e.AgencyLatitude)
                .HasColumnName("AgencyLatitude")
                .HasMaxLength(50);

            entity.Property(e => e.AgencyLongitude)
                .HasColumnName("AgencyLongitude")
                .HasMaxLength(50);

            entity.Property(e => e.AgencyState)
                .HasColumnName("AgencyState")
                .HasMaxLength(1)
                .HasDefaultValue("A")
                .IsRequired();

            entity.Property(e => e.AgencyDateCreated)
                .HasColumnName("AgencyDateCreated")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.Property(e => e.AgencyDateModified)
                .HasColumnName("AgencyDateModified");

            entity.Property(e => e.CompanyId)
                .HasColumnName("CompanyId")
                .IsRequired();

            entity.HasOne(e => e.Company)
                .WithMany(c => c.Agency)
                .HasForeignKey(e => e.CompanyId)
                .HasConstraintName("FK_Agency_Company")
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
