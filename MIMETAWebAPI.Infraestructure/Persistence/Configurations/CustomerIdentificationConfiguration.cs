using Microsoft.EntityFrameworkCore;
using MIMETAWebAPI.Domain.Entities.CreditInversion.Customer;

namespace MIMETAWebAPI.Infraestructure.Persistence.Configurations
{
    public class CustomerIdentificationConfiguration : IEntityTypeConfiguration<CustomerIdentification>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CustomerIdentification> entity)
        {
            entity.ToTable("CustomerIdentification");

            entity.HasKey(e => e.CustomerIdentificationId);

            entity.Property(e => e.CustomerIdentificationId)
                .HasColumnName("CustomerIdentificationId");

            entity.Property(e => e.CustomerId)
                .HasColumnName("CustomerIdentificationId");

            entity.Property(e => e.CustomerId)
                .IsRequired()
                .HasColumnName("CustomerId");

            entity.Property(e => e.DocumentType)
                .HasColumnName("DocumentType")
                .HasMaxLength(20);

            entity.Property(e => e.DocumentNumber)
              .HasColumnName("DocumentNumber")
              .HasMaxLength(50);

            entity.Property(e => e.DocumentDepartment)
              .HasColumnName("DocumentDepartment")
              .HasMaxLength(100);

            entity.Property(e => e.DocumentMunicipality)
                .HasColumnName("DocumentMunicipality")
                .HasMaxLength(100);

            entity.Property(e => e.DocumentCountry)
                .HasColumnName("DocumentCountry")
                .HasMaxLength(100);

            entity.Property(e => e.InstitutionDocumentId)
            .HasColumnName("InstitutionDocumentId");

            entity.Property(e => e.CivilStateDocument)
                .HasColumnName("CivilStateDocument")
                .HasMaxLength(50);

            entity.Property(e => e.CivilState)
                 .HasColumnName("CivilState")
                 .HasMaxLength(50);

            entity.Property(e => e.Gender)
                 .HasColumnName("Gender")
                 .HasMaxLength(20);

            entity.Property(e => e.DateCreated)
                .HasColumnName("DateCreated")
                .IsRequired()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.Property(e => e.DateModified)
                .HasColumnName("DateModified");

            entity.HasOne(e => e.Customer)
                .WithOne(c => c.CustomerIdentification)
                .HasForeignKey<CustomerIdentification>(e => e.CustomerId)
                .HasConstraintName("FK_CustomerIdentification_Customer")
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.InstitutionDocument)
                .WithOne(c => c.CustomerIdentification)
                  .HasForeignKey<CustomerIdentification>(e => e.InstitutionDocumentId)
                  .HasConstraintName("FK_CustomerIdentification_InstitutionDocument")
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
