namespace MIMETAWebAPI.Application.Utils.Interfaces
{
    public interface IEmployeeCodeGenerator
    {
        Task<string> GenerateUniqueEmployeeCodeAsync();
    }
}