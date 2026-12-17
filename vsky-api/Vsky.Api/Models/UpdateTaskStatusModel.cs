using System;

namespace Vsky.Api.Models
{
    public class UpdateTaskStatusModel
    {
        public string Status { get; set; }                
        public DateTime? DueDate { get; set; }        
    }

}
