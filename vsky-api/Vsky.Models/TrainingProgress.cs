using System;

namespace Vsky.Models.Entities
{
    public class TrainingProgress
    {
        public Guid Id { get; set; }

        public Guid VolunteerId { get; set; }
        public Guid VideoId { get; set; }

        public double LastWatchedTime { get; set; }
        public bool Completed { get; set; }

        public DateTime LastUpdated { get; set; }
    }
}