using System.ComponentModel.DataAnnotations;

namespace ShanuraPortal.Core.Entities
{
    public class Invoice
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string InvoiceNo { get; set; } = string.Empty;

        public DateTime Date { get; set; }

        // Associated Address Book entry
        public int? CustomerId { get; set; }
        public Customer? Customer { get; set; }

        // Fields from the mockup
        [StringLength(255)]
        public string? FltVessel { get; set; }

        [StringLength(500)]
        public string? Consignment { get; set; }

        [StringLength(255)]
        public string? ContainerNo { get; set; }

        [StringLength(255)]
        public string? OurRef { get; set; }

        [StringLength(255)]
        public string? CusdecNo { get; set; }

        [StringLength(255)]
        public string? YourRef { get; set; }

        public decimal LessAdvanceReceived { get; set; }

        // Navigation
        public ICollection<InvoiceCharge> Charges { get; set; } = new List<InvoiceCharge>();
    }

    public class InvoiceCharge
    {
        public int Id { get; set; }
        
        public int InvoiceId { get; set; }
        public Invoice? Invoice { get; set; }

        [Required]
        [StringLength(50)]
        public string ChargeCategory { get; set; } = "Statutory"; // "Statutory" or "Delivery"

        [Required]
        [StringLength(300)]
        public string Description { get; set; } = string.Empty;

        public decimal Amount { get; set; }
    }
}
