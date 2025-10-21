using Microsoft.EntityFrameworkCore;
using MIMETAWebAPI.Domain.Entities.Catalogs;

namespace MIMETAWebAPI.Infraestructure.Persistence.Configurations
{
    public class CompanyConfiguration : IEntityTypeConfiguration<Company>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Company> entity)
        {
            entity.ToTable("Company");

            entity.HasKey(e => e.CompanyId);

            entity.Property(e => e.CompanyId)
                .HasColumnName("CompanyId");

            entity.Property(e => e.CompanyBusinessName)
                .HasColumnName("CompanyBusinessName")
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(e => e.CompanyName)
                .HasColumnName("CompanyName")
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.CompanyAddress)
                .HasColumnName("CompanyAddress")
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(e => e.CompanyPhone)
                .HasColumnName("CompanyPhone")
                .HasMaxLength(20);

            entity.Property(e => e.CompanyEmail)
                .HasColumnName("CompanyEmail")
                .HasMaxLength(100);

            entity.Property(e => e.CompanyImagePath)
                .HasColumnName("CompanyImagePath")
                .HasMaxLength(255);

            entity.Property(e => e.CompanyCurrency)
                .HasColumnName("CompanyCurrency")
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(e => e.CompanyNIT)
                .HasColumnName("CompanyNIT")
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(e => e.CompanyState)
                .HasColumnName("CompanyState")
                .HasMaxLength(1)
                .IsRequired()
                .HasDefaultValue("A");

            entity.Property(e => e.CompanyDateCreated)
                .HasColumnName("CompanyDateCreated")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.Property(e => e.CompanyDateModified)
                .HasColumnName("CompanyDateModified");
        }
    }
}
