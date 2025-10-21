using MIMETAWebAPI.Domain.Entities.Access;

namespace MIMETAWebAPI.Domain.Entities.Navigation
{
    public class Menu
    {
        public int MenuId { get; set; }
        public int ModuleId {  get; set; }
        public int? ParentId { get; set; }
        public string MenuName { get; set; } = null!;
        public string MenuDescription { get; set; }
        public string? MenuLabelKey { get; set; }
        public string? MenuLink { get; set; }
        public string? MenuIcon { get; set; }
        public int MenuSortOrder { get; set; }

        public Module Module { get; set; } = null!;
        public Menu? Parent { get; set; }

        public ICollection<Menu> Submenus { get; set; } = new List<Menu>();
        public ICollection<RoleMenuPermission> RoleMenuPermission { get; set; }

    }
}
