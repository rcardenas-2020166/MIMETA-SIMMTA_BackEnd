using MIMETAWebAPI.Domain.Entities.Access;

namespace MIMETAWebAPI.Domain.Entities.Catalogs
{
    public class Role
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public string? RoleDescription { get; set; }
        public char RoleState { get; set; }
        public DateTime RoleDateCreated { get; set; }
        public DateTime? RoleDateModified { get; set; } = null;

        public ICollection<RoleMenuPermission> RoleMenuPermission { get; set; }

    }

}
