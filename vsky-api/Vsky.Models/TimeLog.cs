using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Vsky.Models
{
    [Table("TimeLog")]
    public class TimeLog
    {
        public Guid Id { get; set; }

        public string VolunteerId { get; set; }
        public string ClientId { get; set; }

        public DateTime ClockInTime { get; set; }
        public DateTime? ClockOutTime { get; set; }

        public int? DurationMinutes { get; set; }
    }
}