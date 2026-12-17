using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vsky.Models
{
    public class ClientNote
    {
        public Guid NoteId { get; set; }

        public string ClientId { get; set; }
        public ClientIntake Client { get; set; }

        public string CreatedBy { get; set; }
        public ApplicationUser User { get; set; }

        public string Role { get; set; }
        public string NoteText { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
