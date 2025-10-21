using MIMETAWebAPI.Domain.Entities.Access;

namespace MIMETAWebAPI.Application.Catalogs.DTO
{
    public class RoleDto
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public string? RoleDescription { get; set; }
        public char RoleState { get; set; }
        public DateTime? RoleDateCreated { get; set; } = null;
        public DateTime? RoleDateModified { get; set; } = null;
        public List<ModuleDto> Permissions { get; set; } = new();
    }

    public class CreateRoleDto 
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public string? RoleDescription { get; set; }
        public char RoleState { get; set; }
        public DateTime? RoleDateCreated { get; set; } = null;
        public DateTime? RoleDateModified { get; set; } = null;
        public List<int> MenuIds { get; set; } = new();
    }
}
