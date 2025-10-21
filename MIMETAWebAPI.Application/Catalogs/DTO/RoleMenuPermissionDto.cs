namespace MIMETAWebAPI.Application.Catalogs.DTO
{
    public class RoleMenuPermissionDto
    {
        public int MenuId { get; set; }
        public string MenuName { get; set; }
        public string? MenuDescription { get; set; }
        public string? MenuIcon { get; set; }
        public string? MenuLink { get; set; }
        public bool AccessGranted { get; set; }

        public string ModuleName { get; set; }
    }

    public class ModuleDto
    {
        public int ModuleId { get; set; }
        public string ModuleName { get; set; }
        public string ModuleDescription { get; set; }
        public string ModuleLabelKey { get; set; }
        public string ModuleIcon { get; set; }
        public List<MenuDto> Menus { get; set; } = new();
    }

    public class MenuDto
    {
        public int MenuId { get; set; }
        public string MenuName { get; set; }
        public string MenuDescription { get; set; }
        public string MenuLabelKey { get; set; }
        public string MenuIcon { get; set; }
        public string? MenuLink { get; set; }

        public bool AccessGranted { get; set; }
        public List<MenuDto> Submenus { get; set; } = new();
    }

}
