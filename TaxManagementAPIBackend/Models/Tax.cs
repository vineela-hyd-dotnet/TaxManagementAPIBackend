using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaxManagementAPIBackend.Models
{
    public class Tax
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long TaxFormId { get; set; }

        [Required]
        public string FormType { get; set; } = string.Empty;

        public DateTime FilingDate { get; set; }

        public decimal TotalTaxAmount { get; set; }

        public string? UserId { get; set; }
    }
}
