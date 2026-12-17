using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vsky.Core;

namespace Vsky.Models
{
    public class RequestVerification :  BaseEntity
    {
        public Guid Id { get; set; }
        public string EmailId { get; set; }
        public string Otp { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public DateTime ExpiryTime { get; set; }
        public string Status { get; set; }
    }
}
