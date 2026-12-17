using System;
using System.Collections.Generic;
using Vsky.Api.Framework.Models;
using Vsky.Models;

namespace Vsky.Api.Models
{
    public record VolunteerModels : BaseEntityModel
   
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public DateTime? BirthDate { get; set; }

        public string FullAddress { get; set; }
        public string City { get; set; }
        public string ZipCode { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string EmergencyContactName { get; set; }
        public string EmergencyContactRelationship { get; set; }
        public string EmergencyContactPhoneNumber { get; set; }
        public string AvailableDaysForVolunteering { get; set; }

        public string PreferredTime { get; set; }
        public string VolunteerInterest { get; set; }
        public string AdditionalAssistance { get; set; }
        public string FutureOffering { get; set; }
        public string ParentName { get; set; }

        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        public string SkillExpTraining { get; set; }

        public bool VolunteeredBeforeWithSeniors { get; set; }

        public bool WillingBackgroundCheck { get; set; }

        public string CreatedById { get; set; }

        public DateTime CreatedOnUtc { get; set; }

        public string UpdatedById { get; set; }

        public DateTime? UpdatedOnUtc { get; set; }

        public string Status { get; set; }

        public record VolunteerSearchModel : BaseSearchModel
        {
            public List<string> VolunteerIds { get; set; }

           
            public string Email { get; set; }
            public string Phone { get; set; }

            public string Status { get; set; }

        }

        public record VolunteerListModel : BasePagedListModel<VolunteerModels>
        {

        }
    }
}
