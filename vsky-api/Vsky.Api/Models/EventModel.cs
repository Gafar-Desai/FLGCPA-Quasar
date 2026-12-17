using System;
using System.ComponentModel.DataAnnotations;

namespace Vsky.Api.Models
{
    public class EventModel
    {
        public Guid Id { get; set; }

        public string Title { get; set; }
        public string Subtitle { get; set; }

        public string Date { get; set; }       // No DateTime → string (from your frontend)
        public string Time { get; set; }
        public string Location { get; set; }

        public string Image { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
