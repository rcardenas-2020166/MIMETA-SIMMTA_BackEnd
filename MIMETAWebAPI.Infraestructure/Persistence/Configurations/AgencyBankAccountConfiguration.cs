using Microsoft.EntityFrameworkCore;
using MIMETAWebAPI.Domain.Entities.Catalogs;

namespace MIMETAWebAPI.Infraestructure.Persistence.Configurations
{
    public class AgencyBankAccountConfiguration : IEntityTypeConfiguration<AgencyBankAccount>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<AgencyBankAccount> entity)
        {
            entity.ToTable("AgencyBankAccount");

            entity.HasKey(e => e.AgencyBankAccountId);

            entity.Property(e => e.AgencyBankAccountId)
                .HasColumnName("AgencyBankAccountId")
                .IsRequired();

            entity.Property(e => e.AccountNumber)
                .HasColumnName("AccountNumber")
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(e => e.AccountType)
                .HasColumnName("AccountType")
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(e => e.Currency)
                .HasColumnName("Currency")
                .HasMaxLength(10);

            entity.Property(e => e.AgencyId)
             .HasColumnName("AgencyId")
             .IsRequired();

            entity.Property(e => e.BankId)
             .HasColumnName("BankId")
             .IsRequired();

            entity.Property(e => e.State)
              .HasColumnName("State")
              .HasMaxLength(1)
              .HasDefaultValue("A")
              .IsRequired();

            entity.Property(e => e.DateCreated)
             .HasColumnName("DateCreated")
             .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.Property(e => e.DateModified)
                .HasColumnName("DateModified");

            entity.HasOne(e => e.Agency)
                .WithMany(c => c.AgencyBankAccounts)
                .HasForeignKey(e => e.AgencyId)
                .HasConstraintName("FK_AgencyBankAccount_Agency")
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Bank)
               .WithMany(c => c.AgencyBankAccounts)
               .HasForeignKey(e => e.BankId)
               .HasConstraintName("FK_AgencyBankAccount_Bank")
               .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
