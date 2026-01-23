namespace company.Shared.Events
{
    public class CompanyDeleted
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string CVR { get; set; } = string.Empty;
    }
}
