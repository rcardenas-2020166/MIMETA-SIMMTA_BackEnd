using Microsoft.EntityFrameworkCore;
using MIMETAWebAPI.Domain.Entities.CreditInversion.Customer;

namespace MIMETAWebAPI.Infraestructure.Persistence.Configurations
{
    public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Customer> entity)
        {
            entity.ToTable("Customer");

            entity.HasKey(e => e.CustomerId);

            entity.Property(e => e.CustomerId)
                .HasColumnName("CustomerId");

            entity.Property(e => e.CustomerCode)
                .HasColumnName("CustomerCode")
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(e => e.CustomerType)
                .HasColumnName("CustomerType");

            entity.Property(e => e.NIT)
              .HasColumnName("NIT")
              .HasMaxLength(20);

            // Individual //
            entity.Property(e => e.FullName)
                .HasColumnName("FullName")
                .HasMaxLength(200);

            entity.Property(e => e.Nationality)
              .HasColumnName("Nationality")
              .HasMaxLength(100);

            entity.Property(e => e.OtherNationality)
              .HasColumnName("OtherNationality")
              .HasMaxLength(100);

            entity.Property(e => e.BirthDate)
                .HasColumnName("BirthDate");

            // Juridico //
            entity.Property(e => e.LegalName)
               .HasColumnName("LegalName")
               .HasMaxLength(200);

            entity.Property(e => e.CommercialName)
               .HasColumnName("CommercialName")
               .HasMaxLength(200);

            entity.Property(e => e.ConstitutionDate)
                .HasColumnName("ConstitutionDate");

            entity.Property(e => e.RegistrationNumber)
                .HasColumnName("RegistrationNumber")
                .HasMaxLength(75);

            entity.Property(e => e.Folio)
                .HasColumnName("Folio")
                .HasMaxLength(75);

            entity.Property(e => e.Book)
                .HasColumnName("Book")
                .HasMaxLength(75);

            entity.Property(e => e.CommercialPatentNumber)
                .HasColumnName("CommercialPatentNumber")
                .HasMaxLength(75);

            entity.Property(e => e.CompanyPatentNumber)
                .HasColumnName("CompanyPatentNumber")
                .HasMaxLength(75);

            entity.Property(c => c.State)
                .HasColumnName("State")
                .HasMaxLength(5);

            entity.Property(e => e.DateCreated)
                .HasColumnName("DateCreated")
                .IsRequired()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.Property(e => e.DateModified)
                .HasColumnName("DateModified");

            entity.Property(e => e.IdUserCreated)
                .HasColumnName("IdUserCreated")
                .IsRequired();

            entity.Property(e => e.IdUserModified)
                .HasColumnName("IdUserModified");

            entity.Property(e => e.AgencyId)
                .HasColumnName("AgencyId");

            entity.HasIndex(e => e.CustomerCode)
                .IsUnique()
                .HasDatabaseName("IX_Customer_CustomerCode");

            entity.HasOne(e => e.UserCreated)
                .WithMany()
                .HasForeignKey(e => e.IdUserCreated)
                .HasConstraintName("FK_Customer_UserCreated")
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.UserModified)
                .WithMany()
                .HasForeignKey(e => e.IdUserModified)
                .HasConstraintName("FK_Customer_UserModified")
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.Agency)
                .WithMany()
                .HasForeignKey(e => e.AgencyId)
                .HasConstraintName("FK_Customer_Agency")
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
