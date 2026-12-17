using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;

namespace Vsky.Models
{
    public class ApplicationRole : IdentityRole
    {
        public ApplicationRole() : base() { }

        public ApplicationRole(string name) : base(name) { }

        public string Name { get; set; }
        public string NormalizedName { get; set; }
        public string ConcurrencyStamp { get; set; }
        public string SiteId { get; set; }
        public bool IsPrimaryRole { get; set; }

        public ICollection<ApplicationUserRole> UserRoles { get; set; }

        public virtual ICollection<ApplicationRoleClaim> RoleClaims { get; set; }

        public virtual ICollection<PermissionRecord> PermissionRecords { get; set; }
    }
}