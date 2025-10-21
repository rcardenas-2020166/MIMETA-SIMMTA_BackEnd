namespace MIMETAWebAPI.Application.Navigation.DTO
{
    public class AccessMenuDto
    {
        public int MenuId { get; set; }
        public string MenuName { get; set; }
        public string MenuDescription { get; set; }
        public string? MenuLabelKey { get; set; }
        public string? MenuIcon { get; set; }
        public string? MenuLink { get; set; }
        public List<AccessSubmenuDto> Submenus { get; set; } = new();
    }
}
