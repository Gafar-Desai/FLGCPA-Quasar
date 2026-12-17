using System;
using System.Collections.Generic;
using Vsky.Api.Framework.Models;

namespace Vsky.Api.Models
{
    public record RequestVerificationModel : BaseEntityModel
    {
        public Guid Id { get; set; }
        public string EmailId { get; set; }
        public string Otp { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public DateTime ExpiryTime { get; set; }
        public string Status { get; set; }
    }
}

