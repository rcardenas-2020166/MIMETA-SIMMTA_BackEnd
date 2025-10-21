using Microsoft.EntityFrameworkCore;
using MIMETAWebAPI.Domain.Entities.Navigation;

namespace MIMETAWebAPI.Infraestructure.Persistence.Configurations
{
    public class MenuConfiguration : IEntityTypeConfiguration<Menu>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Menu> entity)
        {
            entity.ToTable("Menu");

            entity.HasKey(e => e.MenuId);

            entity.Property(e => e.MenuId)
                .HasColumnName("MenuId");

            entity.Property(e => e.MenuName)
                .HasColumnName("MenuName")
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.MenuDescription)
                .HasColumnName("MenuDescription")
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(e => e.MenuLabelKey)
                .HasColumnName("MenuLabelKey")
                .HasMaxLength(255);

            entity.Property(e => e.MenuLink)
                .HasColumnName("MenuLink")
                .HasMaxLength(255);

            entity.Property(e => e.MenuIcon)
                .HasColumnName("MenuIcon")
                .HasMaxLength(100);

            entity.Property(e => e.MenuSortOrder)
                .HasColumnName("MenuSortOrder")
                .HasDefaultValue(0);

            entity.HasOne(e => e.Module)
                .WithMany(m => m.Menus)
                .HasForeignKey(e => e.ModuleId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Parent)
                .WithMany(p => p.Submenus)
                .HasForeignKey(e => e.ParentId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
