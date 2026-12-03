namespace BrainleadApi.Sdk.Companies
{
    public class Company
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string? Vat { get; set; }
        public string? FiscalCode { get; set; }
        // The search leaves the email out of each company, and System.Text.Json rejects a missing required member.
        public string? Email { get; set; }
        public string? ExternalId { get; set; }
    }
}
