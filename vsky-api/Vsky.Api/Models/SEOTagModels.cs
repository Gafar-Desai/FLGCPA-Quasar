using System;
using Vsky.Api.Framework.Models;

namespace Vsky.Api.Models
{
    public record SEOTagModel : BaseEntityModel
    {
        public string PageURL { get; set; }
        public string Title { get; set; }
        public string MetaKeywords { get; set; }
        public string MetaDescription { get; set; }
        public bool Deleted { get; set; }

        public record SEOTagSearchModel : BaseSearchModel
        {
            public string Title { get; set; }
        }

        public record SEOTagListModel : BasePagedListModel<SEOTagModel>
        {
        }
    }
}
