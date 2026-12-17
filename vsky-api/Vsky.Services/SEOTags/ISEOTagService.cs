using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vsky.Core;
using Vsky.Models;

namespace Vsky.Services.SEOTags
{
    public interface ISEOTagService
    {
        IPagedList<SEOTag> GetAllSEOTags(string title, string sortBy,
            bool descending, int page = 1, int pageSize = int.MaxValue, bool lookup = false);

        Task<SEOTag> GetById(string id);

        Task<SEOTag> GetByURL(string url);

        void InsertSEOTag(SEOTag entity);

        void UpdateSEOTag(SEOTag entity);        

        void DeleteSEOTag(SEOTag entity);

    }
}
