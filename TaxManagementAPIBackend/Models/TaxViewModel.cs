namespace TaxManagementAPIBackend.Models
{
    public class TaxViewModel
    {
        public long? TaxFormId { get; set; }
        public string? FormType { get; set; }
        public DateTime? FilingDate { get; set; }
        public decimal TotalTaxAmount { get; set; }
        public string? UserId { get; set; }
    }
}
