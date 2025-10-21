using System.ComponentModel.DataAnnotations.Schema;
using MIMETAWebAPI.Domain.Entities.CreditInversion;

namespace MIMETAWebAPI.Domain.Entities.Catalogs
{
    public class User
    {
        public int UserId { get; set; }
        public int RoleId { get; set; }
        public int? AgencyId { get; set; }
        public string FullName { get; set; }
        public string Username { get; set; }
        public string? EmployeeCode { get; set; }
        public string PasswordHash { get; set; }
        public string? Telephone { get; set; }
        public string? Address { get; set; }
        public string? UserEmail { get; set; }
        public DateTime? UserBirthday { get; set; }
        public char? UserGender { get; set; }
        public char State { get; set; }
        [NotMapped]
        public string? QRCode { get; set; }
        public string? QRCodeContent { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime? DateModified { get; set; } = null;

        public Role? Role { get; set; }
        public Agency? Agency { get; set; }
        
        // Navigation Properties for Product relationships
        public ICollection<Product> ProductsCreated { get; set; } = new List<Product>();
        public ICollection<Product> ProductsModified { get; set; } = new List<Product>();
    }
}
