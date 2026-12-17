using System;
using System.ComponentModel.DataAnnotations;

namespace Vsky.Api.Models
{
    public record VideoUpsertModel
    {
        public Guid Id { get; set; }
        [Required]
        [MaxLength(200)]
        public string VideoTitle { get; set; }

        [Required]
        [MaxLength(500)]
        public string VideoUrl { get; set; }
    }
}
