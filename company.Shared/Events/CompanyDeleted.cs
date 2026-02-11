namespace company.Shared.Events
{
    public class CompanyDeleted : IMaskedEvent
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string CVR { get; set; } = string.Empty;
        public DateTime DeletedAt { get; set; }
        public string IBAN { get; set; } = string.Empty;
        public string BIC { get; set; } = string.Empty;
        public string EAN { get; set; } = string.Empty;
        public string AccountNumber { get; set; } = string.Empty;
        public string RegNumber { get; set; } = string.Empty;
        public string VatCode { get; set; } = string.Empty;

        public object MaskData()
        {
             return new CompanyDeleted
            {
                Id = Id,
                DeletedAt = DeletedAt, 
                IBAN = "****",
                BIC  = "****",
                EAN  = "****",
                AccountNumber  = "****",
                RegNumber  = "****",
                VatCode  = "****"
            };
        }
    }
}
