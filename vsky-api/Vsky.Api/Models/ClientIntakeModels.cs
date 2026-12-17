using System;
using System.Collections.Generic;
using Vsky.Api.Framework.Models;

namespace Vsky.Api.Models
{
    public record ClientIntakeModel : BaseEntityModel
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string ServiceStatus { get; set; }
        public string ServiceRequired { get; set; }
        public string OtherService { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string PrimaryLanguage { get; set; }
        public bool? NeedsTranslationSupport { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string ZipCode { get; set; }
        public string PhoneNumber { get; set; }
        public string EmailAddress { get; set; }
        public string PreferredContactMethods { get; set; }

        public string CreatedById { get; set; }

        public DateTime CreatedOnUtc { get; set; }

        public string UpdatedById { get; set; }

        public DateTime? UpdatedOnUtc { get; set; }
        public string AdminNote { get; set; }

        public record ClientIntakeSearchModel : BaseSearchModel
        {
            //public string ServiceId { get; set; }
            public List<string> ServiceIds { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string ServiceStatus { get; set; }
            public DateTime? DateOfBirth { get; set; }
            public string Gender { get; set; }
            public string PrimaryLanguage { get; set; }
            public bool? NeedsTranslationSupport { get; set; }
            public string PhoneNumber { get; set; }
            public string Address { get; set; }
            public string City { get; set; }
            public string ZipCode { get; set; }
            public string EmailAddress { get; set; }
        }

        public record ClientIntakeListModel : BasePagedListModel<ClientIntakeModel>
        {

        }
    }
}
