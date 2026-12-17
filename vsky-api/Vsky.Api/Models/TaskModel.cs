using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Vsky.Api.Models
{
    [Table("Tasks")]
    public class TaskModel
    {
        public Guid Id { get; set; }

        public Guid VolunteerId { get; set; }
        public VolunteerModels Volunteer { get; set; }   // Optional: Include if needed in GET API

        public Guid ClientId { get; set; }
        public ClientIntakeModel Client { get; set; }    // For returning client info

        public string TaskTitle { get; set; }

        public DateTime AssignedDate { get; set; }
        public DateTime? DueDate { get; set; }

        public string Status { get; set; }   // Pending / Completed / InProgress

        // Audit info
        public DateTime CreatedOnUtc { get; set; }

        public string UpdatedById { get; set; }
        public string Note { get; set; }
        public string AdminNote { get; set; }
        public string AssignmentDetails { get; set; }
    }
}
