namespace MIMETAWebAPI.Application.Navigation.DTO
{
    public class AccessModuleDto
    {
        public int ModuleId { get; set; }
        public string ModuleName { get; set; }
        public string ModuleDescription { get; set; }
        public string? ModuleLabelKey { get; set; }
        public string? ModuleIcon { get; set; }
        public int ModuleSortOrder { get; set; }
        public List<AccessMenuDto> Menus { get; set; } = new();
    }

    public class ActionsAccessModuleDto 
    {
        public string ModuleName { get; set; }
        public string ModuleDescription { get; set; }
        public string ModuleIcon { get; set; }
    }

    public class UpdateModulesOrderDto
    {
        public int ModuleId { get; set; }
        public int SortOrder { get; set; }
    }

    public class ActionsAccessMenuDto
    {
        public string MenuName { get; set; }
        public string MenuDescription { get; set; }
        public string MenuIcon { get; set; }
        public int ModuleId { get; set; }
        public int? ParentId { get; set; }
    }
}
