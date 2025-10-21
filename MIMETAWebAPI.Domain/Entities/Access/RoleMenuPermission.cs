using MIMETAWebAPI.Domain.Entities.Catalogs;
using MIMETAWebAPI.Domain.Entities.Navigation;

namespace MIMETAWebAPI.Domain.Entities.Access
{
    public class RoleMenuPermission
    {
        public int RoleMenuPermissionId { get; set; }
        public int RoleId { get; set; }
        public int MenuId { get; set; }
        public bool AccessGranted { get; set; }
        public DateTime DateGranted { get; set; }
        public Role Role { get; set; }
        public Menu Menu { get; set; }
    }
}
