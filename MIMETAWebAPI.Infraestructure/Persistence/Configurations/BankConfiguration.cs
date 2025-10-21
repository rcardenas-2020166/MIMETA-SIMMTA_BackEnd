using Microsoft.EntityFrameworkCore;
using MIMETAWebAPI.Domain.Entities.Catalogs;

namespace MIMETAWebAPI.Infraestructure.Persistence.Configurations
{
    public class BankConfiguration : IEntityTypeConfiguration<Bank>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Bank> entity)
        {
            entity.ToTable("Bank");
            entity.HasKey(b => b.BankId);
            entity.Property(b => b.BankId)
                .HasColumnName("BankId");
            entity.Property(b => b.BankName)
                .HasColumnName("BankName")
                .HasMaxLength(100)
                .IsRequired();
            entity.Property(b => b.BankDateCreated).HasColumnName("BankDateCreated").HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(b => b.BankDateModified).HasColumnName("BankDateModified");
        }
    }
}
