using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Vsky.Core;
using Vsky.Data;
using Vsky.Models;
using System.Linq.Dynamic.Core;
using Microsoft.EntityFrameworkCore;

namespace Vsky.Services.SEOTags
{
    public class SEOTagService : ISEOTagService
    {
        #region Fields

        private readonly IRepository<SEOTag> _seoTagRepository;

        #endregion

        #region Ctor

        public SEOTagService(IRepository<SEOTag> seoTagRepository)
        {
            _seoTagRepository = seoTagRepository;
        }

        #endregion
        #region Private Methods

        private static string GetOrderBy(string orderBy)
        {
            return orderBy;
        }

        #endregion

        #region Public Methods
        public IPagedList<SEOTag> GetAllSEOTags(string title, string sortBy, bool descending, int page = 1, int pageSize = int.MaxValue, bool lookup = false)
        {
            var query = _seoTagRepository.Table.Where(x => !x.Deleted);

            if (!string.IsNullOrWhiteSpace(title))
         
   {
                query = query.Where(x => x.Title.Contains(title));
            }

            if (!string.IsNullOrWhiteSpace(sortBy))
            {
                var orderBy = $"{sortBy} {(descending ? "desc" : "asc")}";
                query = query.OrderBy(orderBy);
            }
            else
            {
                query = query.OrderBy(x => x.Title);
            }

            // Ensure proper projection
            var projectedQuery = lookup
                ? query.Select(x => new SEOTag { Id = x.Id, Title = x.Title })
                : query.Select(x => new SEOTag
                {
                    Id = x.Id,
                    Title = x.Title,
                    MetaKeywords = x.MetaKeywords,
                    MetaDescription = x.MetaDescription,
                    PageURL = x.PageURL
                });
            //var stringQry = projectedQuery.ToQueryString();
            var list = new PagedList<SEOTag>(projectedQuery, page, pageSize);
            return list;
        }
        public void InsertSEOTag(SEOTag entity)
        {
            _seoTagRepository.Insert(entity);
        }
        public async Task<SEOTag> GetById(string id)
        {
            var query = _seoTagRepository.Table;

            query = query.Where(x => x.Id == id);

            query = query.Where(x => !x.Deleted);

            var item = await query.FirstOrDefaultAsync();

            return item;
        }
        public void UpdateSEOTag(SEOTag entity)
        {
            _seoTagRepository.Update(entity);
        }

        public void DeleteSEOTag(SEOTag entity)
        {
            entity.Deleted = true;

            _seoTagRepository.Update(entity);
        }

        public async Task<SEOTag> GetByURL(string url)
        {
            try
            {
                var query = _seoTagRepository.Table;

                //if(url=="/home")
                //{
                //    url = "/";
                //}

                query = query.Where(x => x.PageURL.Trim().ToLower() == url.Trim().ToLower());

                query = query.Where(x => !x.Deleted);

                var item = await query.FirstOrDefaultAsync();

                return item;
            }
            catch (Exception ex)
            {
                var SEOTag = new SEOTag();
                SEOTag.Title = ex.Message;
                SEOTag.MetaDescription = ex.InnerException.Message;
                return SEOTag;// (ex.Message + "====" + ex.InnerException.Message);
            }
        }

        #endregion
    }
}
