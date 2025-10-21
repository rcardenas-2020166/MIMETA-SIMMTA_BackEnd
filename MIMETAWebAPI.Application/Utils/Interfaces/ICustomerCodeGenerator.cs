namespace MIMETAWebAPI.Application.Utils.Interfaces
{
    public interface ICustomerCodeGenerator
    {
        Task<string> GenerateUniqueCustomerCodeAsync(int? agencyId, string? customerType);
    }
}
