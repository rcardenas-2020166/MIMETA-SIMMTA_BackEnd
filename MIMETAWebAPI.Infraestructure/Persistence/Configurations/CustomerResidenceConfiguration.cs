using Microsoft.EntityFrameworkCore;
using MIMETAWebAPI.Domain.Entities.CreditInversion.Customer;

namespace MIMETAWebAPI.Infraestructure.Persistence.Configurations
{
    public class CustomerResidenceConfiguration : IEntityTypeConfiguration<CustomerResidence>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CustomerResidence> entity)
        {
            entity.ToTable("CustomerResidence");

            entity.HasKey(e => e.CustomerResidenceId);

            entity.Property(e => e.CustomerResidenceId)
                .HasColumnName("CustomerResidenceId");

            entity.Property(e => e.CustomerId)
                .IsRequired()
                .HasColumnName("CustomerId");

            entity.Property(e => e.ResidenceAddress)
                .HasColumnName("ResidenceAddress")
                .HasMaxLength(255);

            entity.Property(e => e.ResidenceType)
                .HasColumnName("ResidenceType")
                .HasMaxLength(50);

            entity.Property(e => e.ResidenceDepartment)
              .HasColumnName("ResidenceDepartment")
              .HasMaxLength(100);

            entity.Property(e => e.ResidenceMunicipality)
                .HasColumnName("ResidenceMunicipality")
                .HasMaxLength(100);

            entity.Property(e => e.ResidenceTime)
                .HasColumnName("ResidenceTime")
                .HasMaxLength(50);

            entity.Property(e => e.ResidenceLatitude)
                .HasColumnName("ResidenceLatitude")
                .HasMaxLength(20);

            entity.Property(e => e.ResidenceLongitude)
                .HasColumnName("ResidenceLongitude")
                .HasMaxLength(20);

            entity.Property(e => e.ResidenceTimeUnit)
                 .HasColumnName("ResidenceTimeUnit")
                 .HasMaxLength(50);

            entity.Property(e => e.DateCreated)
                .HasColumnName("DateCreated")
                .IsRequired()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.Property(e => e.DateModified)
                .HasColumnName("DateModified");

            entity.HasOne(e => e.Customer)
                .WithOne(c => c.CustomerResidence)
                .HasForeignKey<CustomerResidence>(e => e.CustomerId)
                .HasConstraintName("FK_CustomerResidence_Customer")
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
