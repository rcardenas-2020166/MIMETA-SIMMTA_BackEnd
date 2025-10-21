using Microsoft.EntityFrameworkCore;
using MIMETAWebAPI.Domain.Entities.Catalogs;

namespace MIMETAWebAPI.Infraestructure.Persistence.Configurations 
{
    public class InstitutionDocumentConfiguration : IEntityTypeConfiguration<InstitutionDocument>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<InstitutionDocument> entity)
        {
            entity.ToTable("InstitutionDocument");
            entity.HasKey(b => b.InstitutionDocumentId);
            entity.Property(b => b.InstitutionDocumentId)
                .HasColumnName("InstitutionDocumentId");
            entity.Property(b => b.InstitutionDocumentName)
                .HasColumnName("InstitutionDocumentName")
                .HasMaxLength(150)
                .IsRequired();
        }
    }
}
