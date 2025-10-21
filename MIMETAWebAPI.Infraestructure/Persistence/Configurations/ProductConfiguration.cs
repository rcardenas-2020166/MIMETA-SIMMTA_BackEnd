using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MIMETAWebAPI.Domain.Entities.CreditInversion;

namespace MIMETAWebAPI.Infraestructure.Persistence.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> entity)
        {
            entity.ToTable("Product");
            entity.HasKey(p => p.ProductId);
            
            entity.Property(p => p.ProductId)
                .HasColumnName("ProductId");
                
            entity.Property(p => p.ProductName)
                .HasColumnName("ProductName")
                .HasMaxLength(150)
                .IsRequired();
                
            entity.Property(p => p.ProductDescription)
                .HasColumnName("ProductDescription")
                .HasMaxLength(300);
                
            // Financial Conditions
            entity.Property(p => p.MinAmount)
                .HasColumnName("MinAmount")
                .HasColumnType("decimal(18,2)")
                .IsRequired();
                
            entity.Property(p => p.MaxAmount)
                .HasColumnName("MaxAmount")
                .HasColumnType("decimal(18,2)")
                .IsRequired();
                
            entity.Property(p => p.MinInstallments)
                .HasColumnName("MinInstallments")
                .IsRequired();
                
            entity.Property(p => p.MaxInstallments)
                .HasColumnName("MaxInstallments")
                .IsRequired();
                
            entity.Property(p => p.PaymentFrequency)
                .HasColumnName("PaymentFrequency")
                .HasMaxLength(50)
                .IsRequired();
                
            entity.Property(p => p.InterestRate)
                .HasColumnName("InterestRate")
                .HasColumnType("decimal(5,2)")
                .IsRequired();
                
            entity.Property(p => p.LateFee)
                .HasColumnName("LateFee")
                .HasColumnType("decimal(5,2)")
                .IsRequired();
                
            // Contract file
            entity.Property(p => p.ContractUrl)
                .HasColumnName("ContractUrl")
                .HasMaxLength(500);
                
            // Metadata
            entity.Property(p => p.Status)
                .HasColumnName("Status")
                .HasMaxLength(1)
                .HasDefaultValue('A')
                .IsRequired();
                
            entity.Property(p => p.DateCreated)
                .HasColumnName("DateCreated")
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .IsRequired();
                
            entity.Property(p => p.DateModified)
                .HasColumnName("DateModified");
                
            entity.Property(p => p.IdUserCreated)
                .HasColumnName("IdUserCreated")
                .IsRequired();
                
            entity.Property(p => p.IdUserModified)
                .HasColumnName("IdUserModified");

            // Foreign Key Relationships
            entity.HasOne(p => p.UserCreated)
                .WithMany(u => u.ProductsCreated)
                .HasForeignKey(p => p.IdUserCreated)
                .HasConstraintName("FK_Product_UserCreated")
                .OnDelete(DeleteBehavior.Restrict);
                
            entity.HasOne(p => p.UserModified)
                .WithMany(u => u.ProductsModified)
                .HasForeignKey(p => p.IdUserModified)
                .HasConstraintName("FK_Product_UserModified")
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}

