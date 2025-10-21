using Microsoft.EntityFrameworkCore;
using MIMETAWebAPI.Domain.Entities.Auth;

namespace MIMETAWebAPI.Infraestructure.Persistence.Configurations
{
    public class UserSessionConfiguration : IEntityTypeConfiguration<UserSession>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<UserSession> entity)
        {
            entity.ToTable("UserSessions");

            entity.HasKey(e => e.SessionId);

            entity.Property(e => e.SessionId)
                .HasColumnName("SessionId")
                .HasMaxLength(255)
                .IsRequired();

            entity.Property(e => e.UserId)
                .HasColumnName("UserId")
                .IsRequired();

            entity.Property(e => e.TokenHash)
                .HasColumnName("TokenHash")
                .HasMaxLength(255)
                .IsRequired();

            entity.Property(e => e.CreatedAt)
                .HasColumnName("CreatedAt")
                .IsRequired();

            entity.Property(e => e.ExpiresAt)
                .HasColumnName("ExpiresAt")
                .IsRequired();

            entity.Property(e => e.IsActive)
                .HasColumnName("IsActive")
                .IsRequired();

            entity.Property(e => e.DeviceInfo)
                .HasColumnName("DeviceInfo")
                .HasMaxLength(500);

            entity.Property(e => e.IPAddress)
                .HasColumnName("IPAddress")
                .HasMaxLength(45);

            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .HasConstraintName("FK_UserSession_User")
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
