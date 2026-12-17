using System;
using Vsky.Api.Framework.Models;

namespace Vsky.Api.Models
{
    public record ContactUsModel : BaseEntityModel
    {
        public bool Active { get; set; }
        public string FullName { get; set; }
        public string EmailAddress { get; set; }
        public string PhoneNo { get; set; }
        public string ProductOfInterest { get; set; }
        public string AdditonalComment { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public bool Deleted { get; set; }

        public string[] ProductOfInterestArray { get; set; }
        
        public string RecaptchaToken { get; set; } // 🔐 Add the token from frontend
    }

    public record FSContactUsSearchModel : BaseSearchModel
    {
        public string ReferenceId { get; set; }
        public string FullName { get; set; }
        public string EmailAddress { get; set; }
        public string PhoneNo { get; set; }
        public string ProductOfInterest { get; set; }
        public string AdditonalComment { get; set; }
    }

    public record FSContactUsListModel : BasePagedListModel<ContactUsModel>
    {

    }
}
