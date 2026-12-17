using System;

namespace Vsky.Api.Models
{
    public class GalleryImage
    {
        public Guid Id { get; set; }
        public string FileName { get; set; }
        public string ImageUrl { get; set; }  
        public string Caption { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsThumbnail { get; set; }
    }

}
