using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vsky.Models
{
    [Table("Tasks")]
    public class Task
    {
        public Guid Id { get; set; }   

        public string VolunteerId { get; set; }
        public Volunteers Volunteer { get; set; }
        public string AssignmentDetails { get; set; }
        public string ClientId { get; set; }
        public ClientIntake Client { get; set; }

        public DateTime? DueDate { get; set; }
        public string Status { get; set; }

        public DateTime CreatedOnUtc { get; set; }

        public string Note { get; set; }
        public string AdminNote { get; set; }
        public DateTime? CompletedDate { get; set; }
    }

}
