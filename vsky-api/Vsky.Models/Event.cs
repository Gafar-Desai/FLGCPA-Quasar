using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vsky.Models
{
    public class Event
    {
        public Guid Id { get; set; }

        public string Title { get; set; }
        public string Subtitle { get; set; }

        public string Image_Url { get; set; }  // Matches DB column "image_url"

        public DateTime Event_Date { get; set; } // Matches "event_date"

        public string Location { get; set; }

        public string Time { get; set; }

        public DateTime Created_At { get; set; }
        public DateTime? Updated_At { get; set; }
    }
}
