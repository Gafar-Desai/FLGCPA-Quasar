using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vsky.Core;

namespace Vsky.Models
{
    public class CompanyEmployeeMapping : BaseEntity
    {
        public string CompanyId { get; set; }
        public string EmployeeId { get; set; }
        public string Role { get; set; }
        public virtual Employee Employee { get; set; }

        public virtual Company Company { get; set; }
    }
}
