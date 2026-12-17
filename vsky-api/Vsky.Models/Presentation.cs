using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Vsky.Models
{

    public class Presentation
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Title { get; set; }
        public string Description { get; set; }
        public string Image { get; set; }
        public string PresentationLink { get; set; }
        public string VideoLink { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

}
