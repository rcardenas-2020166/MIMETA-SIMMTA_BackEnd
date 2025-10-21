namespace MIMETAWebAPI.Application.Security.Interfaces
{
    public interface IPasswordHasher
    {
        string Hash(string password);
        bool verify(string password, string hashedPassword);
        string Encrypt(string password);
        string Decrypt(string password);
    }
}
