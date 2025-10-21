using Microsoft.EntityFrameworkCore;
using MIMETAWebAPI.Domain.Entities.Catalogs;

namespace MIMETAWebAPI.Infraestructure.Persistence.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<User> entity)
        {
            entity.ToTable("User");
            entity.HasKey(u => u.UserId);
            entity.Property(u => u.UserId).HasColumnName("UserId");
            entity.Property(u => u.FullName).HasColumnName("FullName").HasMaxLength(100);
            entity.Property(u => u.Username).HasColumnName("Username").HasMaxLength(50);
            entity.Property(u => u.EmployeeCode).HasColumnName("EmployeeCode").HasMaxLength(20);
            entity.Property(u => u.PasswordHash).HasColumnName("PasswordHash");
            entity.Property(u => u.Telephone).HasColumnName("Telephone").HasMaxLength(20);
            entity.Property(u => u.Address).HasColumnName("Address").HasMaxLength(200);
            entity.Property(u => u.UserEmail).HasColumnName("UserEmail").HasMaxLength(100);
            entity.Property(u => u.UserBirthday).HasColumnName("UserBirthday");
            entity.Property(u => u.UserGender).HasColumnName("UserGender").HasMaxLength(1);
            entity.Property(u => u.State).HasColumnName("State").HasMaxLength(1);
            entity.Property(u => u.QRCodeContent).HasColumnName("QRCodeContent").HasMaxLength(255);
            entity.Property(u => u.RoleId).HasColumnName("RoleId");
            entity.Property(u => u.AgencyId).HasColumnName("AgencyId").IsRequired(false);
            entity.Property(u => u.DateCreated).HasColumnName("DateCreated").HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(u => u.DateModified).HasColumnName("DateModified");

            entity.HasOne(u => u.Role)
             .WithMany()
             .HasForeignKey(u => u.RoleId)
             .HasConstraintName("FK_User_Role")
             .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(u => u.Agency)
             .WithMany()
             .HasForeignKey(u => u.AgencyId)
             .HasConstraintName("FK_User_Agency")
             .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
