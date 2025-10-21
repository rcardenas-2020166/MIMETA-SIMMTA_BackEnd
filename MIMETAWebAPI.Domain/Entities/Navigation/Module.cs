
namespace MIMETAWebAPI.Domain.Entities.Navigation
{
    public class Module
    {
        public int ModuleId { get; set; }
        public string ModuleName { get; set; }
        public string ModuleDescription { get; set; }
        public string? ModuleLabelKey { get; set; }
        public string? ModuleIcon {  get; set; }
        public int ModuleSortOrder { get; set; }

        public ICollection<Menu> Menus { get; set; }

    }
}
