namespace company.Api.Events
{
    public class CompanyCreated
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string CVR { get; set; } = string.Empty;
        public CompanyStatus Status { get; set; }
        public string contact_name { get; set; } = string.Empty;
        public string contact_email { get; set; } = string.Empty;
        public string contact_phone { get; set; } = string.Empty;
        public string Street { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public ushort Zip { get; set; } // postnummer



        public enum CompanyStatus
        {
            Førstekontakt,
            Afslag,
            Fremtidig,
            Process,
            Interesseret,
            Søgende,
            Review
        }
    }
}
