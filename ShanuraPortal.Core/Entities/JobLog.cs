using System;
using System.ComponentModel.DataAnnotations;

namespace ShanuraPortal.Core.Entities
{
    public class JobLog
    {
        public int Id { get; set; }

        [Required]
        public DateTime Date { get; set; } = DateTime.Today;

        [Required, MaxLength(100)]
        public string JobNumber { get; set; } = string.Empty;

        [Required, MaxLength(300)]
        public string Consignee { get; set; } = string.Empty;

        [MaxLength(300)]
        public string? Exporter { get; set; }

        public int NoOfPackages { get; set; }

        [MaxLength(300)]
        public string? Consignment { get; set; }

        [MaxLength(200)]
        public string? VesselVoyage { get; set; }

        [MaxLength(200)]
        public string? BillOrAirwayBillNo { get; set; }

        public DateTime? ClearanceDate { get; set; }

        [MaxLength(1000)]
        public string? Remark { get; set; }
    }
}
