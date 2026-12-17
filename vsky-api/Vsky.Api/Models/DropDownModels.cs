using Vsky.Api.Framework.Models;

namespace Vsky.Api.Models
{
    public record DropDownModel : BaseEntityModel
    {
        public string DropDownTypeId { get; set; }

        public string DropDownValue { get; set; }

        public bool Active { get; set; }

        public virtual DropDownModel DropDownType { get; set; }
    }

    public record DropDownSearchModel : BaseSearchModel
    {
        public string DropDownTypeId { get; set; }
    }

    public record DropDownListModel : BasePagedListModel<DropDownModel>
    {
    }

    public record DropDownViewModel : BaseEntityModel
    {
        public string DropDownTypeId { get; set; }

        public string DropdownValue { get; set; }
    }
}