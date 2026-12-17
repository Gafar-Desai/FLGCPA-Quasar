using System;
using Vsky.Core;

namespace Vsky.Models;

public class DropDown : BaseEntity
{
    public string DropDownTypeId { get; set; }

    public string DropDownValue { get; set; }

    public DateTime CreatedOnUtc { get; set; }

    public string CreatedById { get; set; }

    public DateTime? UpdatedOnUtc { get; set; }

    public string UpdatedById { get; set; }

    public bool Active { get; set; }

    public bool Deleted { get; set; }

    public virtual DropDown DropDownType { get; set; }
}