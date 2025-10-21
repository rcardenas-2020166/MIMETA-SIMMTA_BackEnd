namespace MIMETAWebAPI.Domain.Enums
{
    public static class CustomerState
    {
        public const string Active = "A";
        public const string Incomplete = "IC";
        public const string Inactive = "I";

        private static readonly Dictionary<string, string> _descriptions = new()
        {
            { Active, "Activo" },
            { Incomplete, "Incompleto" },
            { Inactive, "Inactivo" }
        };

        public static string GetDescription(string state)
        {
            return _descriptions.TryGetValue(state, out var desc)
                ? desc
                : "Desconocido";
        }
    }
}
