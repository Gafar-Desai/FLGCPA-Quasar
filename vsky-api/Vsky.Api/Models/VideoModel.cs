using System;
using Vsky.Api.Framework.Models;

namespace Vsky.Api.Models
{
    public record VideoModel : BaseEntityModel
    {
        public Guid Id { get; set; }
        public string VideoTitle { get; set; }
        public string VideoUrl { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
