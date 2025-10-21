using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MIMETAWebAPI.Domain.Entities.Catalogs;

namespace MIMETAWebAPI.Domain.Entities.Auth
{
    [Table("UserSessions")]
    public class UserSession
    {
        [Key]
        [StringLength(255)]
        public string SessionId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        [StringLength(255)]
        public string TokenHash { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; }

        [Required]
        public DateTime ExpiresAt { get; set; }

        [Required]
        public bool IsActive { get; set; }

        [StringLength(500)]
        public string DeviceInfo { get; set; }

        [StringLength(45)]
        public string IPAddress { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }
}
