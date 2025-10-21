namespace MIMETAWebAPI.Application.Navigation.DTO
{
    public class AccessSubmenuDto
    {
        public int MenuId { get; set; }
        public string MenuName { get; set; } = null!;
        public string MenuDescription { get; set; }
        public string? MenuLabelKey { get; set; }
        public string? MenuIcon { get; set; }
        public string? MenuLink { get; set; }
    }
}
