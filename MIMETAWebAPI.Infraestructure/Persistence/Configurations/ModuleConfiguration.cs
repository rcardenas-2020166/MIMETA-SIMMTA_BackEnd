using Microsoft.EntityFrameworkCore;
using MIMETAWebAPI.Domain.Entities.Navigation;

namespace MIMETAWebAPI.Infraestructure.Persistence.Configurations
{
    public class ModuleConfiguration : IEntityTypeConfiguration<Module>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Module> entity)
        {
            entity.ToTable("Module");

            entity.HasKey(e => e.ModuleId);

            entity.Property(e => e.ModuleId)
                .HasColumnName("ModuleId");

            entity.Property(e => e.ModuleName)
                .HasColumnName("ModuleName")
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.ModuleDescription)
                .HasColumnName("ModuleDescription")
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(e => e.ModuleLabelKey)
                .HasColumnName("ModuleLabelKey")
                .HasMaxLength(255);

            entity.Property(e => e.ModuleIcon)
                .HasColumnName("ModuleIcon")
                .HasMaxLength(100);

            entity.Property(e => e.ModuleSortOrder)
                .HasColumnName("ModuleSortOrder")
                .HasDefaultValue(0);

            entity.HasMany(e => e.Menus)
                .WithOne(m => m.Module)
                .HasForeignKey(m => m.ModuleId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
