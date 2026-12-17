using System;
using System.ComponentModel.DataAnnotations.Schema;
using Vsky.Core;

namespace Vsky.Models
{
    public class ContactUs : BaseEntity
    {
        public string ReferenceId { get; set; }

        public bool Active { get; set; }
        public string FullName { get; set; }
        public string EmailAddress { get; set; }
        public string PhoneNo { get; set; }
        public string ProductOfInterest { get; set; }
        public string AdditonalComment { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public bool Deleted { get; set; }
        //public string RecaptchaToken { get; set; }  // ✅ Must be added

    }
}
