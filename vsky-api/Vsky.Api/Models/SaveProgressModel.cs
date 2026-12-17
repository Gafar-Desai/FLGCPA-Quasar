using System;

namespace Vsky.Api.Models
{
    public class SaveProgressModel
    {
        public Guid VolunteerId { get; set; }
        public Guid VideoId { get; set; }
        public double LastWatchedTime { get; set; }
    }
}