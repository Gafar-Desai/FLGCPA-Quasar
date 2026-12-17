using System;
using Vsky.Models;

namespace Vsky.Api.Models
{
    public class AssignClientModel
    {
        public string VolunteerId { get; set; }
        public string ClientId { get; set; }
        //public DateTime? DueDate { get; set; }
        //public string Note { get; set; }
        public string AssignmentDetails { get; set; }
    }
}

