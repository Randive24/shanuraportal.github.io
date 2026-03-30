using System;
using System.ComponentModel.DataAnnotations;

namespace ShanuraPortal.Core.Entities
{
    public class AttendanceRecord
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string EmployeeName { get; set; } = string.Empty;

        [Required]
        public DateTime Date { get; set; } = DateTime.Today;

        [Required]
        public TimeSpan CheckInTime { get; set; }

        public TimeSpan? CheckOutTime { get; set; }
    }
}
