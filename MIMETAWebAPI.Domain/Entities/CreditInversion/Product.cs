using MIMETAWebAPI.Domain.Entities.Catalogs;

namespace MIMETAWebAPI.Domain.Entities.CreditInversion
{
    public class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string? ProductDescription { get; set; }
        
        // Financial Conditions
        public decimal MinAmount { get; set; }
        public decimal MaxAmount { get; set; }
        public int MinInstallments { get; set; }
        public int MaxInstallments { get; set; }
        public string PaymentFrequency { get; set; }
        public decimal InterestRate { get; set; }
        public decimal LateFee { get; set; }
        
        // Contract file
        public string? ContractUrl { get; set; }
        
        // Metadata
        public char Status { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime? DateModified { get; set; }
        public int IdUserCreated { get; set; }
        public int? IdUserModified { get; set; }

        // Navigation Properties
        public User UserCreated { get; set; }
        public User? UserModified { get; set; }
    }
}

