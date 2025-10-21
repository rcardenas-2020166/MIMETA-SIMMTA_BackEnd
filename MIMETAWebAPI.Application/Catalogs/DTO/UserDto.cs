
namespace MIMETAWebAPI.Application.Catalogs.DTO
{
    public class UserDto
    {
        public int AgencyId { get; set; }
        public int RoleId { get; set; }
        public string FullName { get; set; }
        public string Username { get; set; }
        public string? EmployeeCode { get; set; }
        public string Password { get; set; } 
        public string? Telephone { get; set; }
        public string? Address { get; set; } 
        public string? UserEmail { get; set; }
        public DateTime? UserBirthday { get; set; }
        public char? UserGender { get; set; }
        public char State { get; set; }
        public DateTime? DateCreated { get; set; }
        public DateTime? DateModified { get; set; }
    }

    public class DocumentUserDto 
    {
        public string QRCodeUser { get; set; }
        public string DocumentName { get; set; }
    }
}