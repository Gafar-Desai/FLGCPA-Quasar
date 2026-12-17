using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vsky.Core;
using Vsky.Data;
using Vsky.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Vsky.Services.NEFLContactUs
{
    public class ContactUsService : IContactUsService
    {
        private readonly IRepository<ContactUs> _FSContactUsRepository;

        public ContactUsService(IRepository<ContactUs> fsContactUsRepository)
        {
            _FSContactUsRepository = fsContactUsRepository;
        }

        private static string GetOrderBy(string orderBy)
        {
            return orderBy;
        }

        public IPagedList<ContactUs> GetAllFSContactUs(string ReferenceId, bool Active, string FullName, string EmailAddress, string PhoneNo, string ProductOfInterest, string AdditonalComment, string sortBy, bool descending, int page = 1, int pageSize = int.MaxValue)
        {
            var query = _FSContactUsRepository.Table;

            // global filter
            query = query.Where(x => !x.Deleted);

            // custom filter
            if(Active)
                query = query.Where(x => x.Active == true);

            if (!string.IsNullOrWhiteSpace(ReferenceId))
                query = query.Where(x => x.ReferenceId == ReferenceId);
            
            if (!string.IsNullOrWhiteSpace(FullName))
                query = query.Where(x => x.FullName.Contains(FullName));

            if (!string.IsNullOrWhiteSpace(EmailAddress))
                query = query.Where(x => x.EmailAddress.Contains(EmailAddress));

            if (!string.IsNullOrWhiteSpace(PhoneNo))
                query = query.Where(x => x.PhoneNo == PhoneNo);

            if (!string.IsNullOrWhiteSpace(ProductOfInterest))
                query = query.Where(x => x.ProductOfInterest == ProductOfInterest);
            
            if (!string.IsNullOrWhiteSpace(AdditonalComment))
                query = query.Where(x => x.AdditonalComment == AdditonalComment);

            //sorting
            if (!string.IsNullOrWhiteSpace(sortBy))
            {
                var orderBy = $"{GetOrderBy(sortBy)} {(descending ? "desc" : "asc")}";
                query = query.OrderBy(orderBy);
            }
            else
                query = query.OrderBy(x => x.CreatedOnUtc);

            query = query.Select(x => new ContactUs
            {
                Id = x.Id,
                ReferenceId = x.ReferenceId,
                Active = x.Active,
                FullName = x.FullName,
                EmailAddress = x.EmailAddress,
                PhoneNo = x.PhoneNo,
                ProductOfInterest = trimAtSecondComma(x.ProductOfInterest),// .Length > 35 ? x.ProductOfInterest.Substring(0, 35) + "..." : x.ProductOfInterest,
                AdditonalComment = x.AdditonalComment,
                CreatedOnUtc = x.CreatedOnUtc,
                Deleted = x.Deleted,
                //FSReferenceByMaster = new FSReferenceByMaster
                //{
                //    Id = x.FSReferenceByMaster.Id,
                //    FullName = x.FSReferenceByMaster.FullName,
                //    EmailAddress = x.FSReferenceByMaster.EmailAddress,
                //    Designation = x.FSReferenceByMaster.Designation,
                //},
            });

            var list = new PagedList<ContactUs>(query, page, pageSize);

            return list;
        }

        private static string trimAtSecondComma(string str)
        {
            string formattedInput = Regex.Replace(str, ",(\\S)", ", $1");
            int firstCommaIndex = formattedInput.IndexOf(',');
            int secondCommaIndex = formattedInput.IndexOf(',', firstCommaIndex + 1);
            return secondCommaIndex != -1 ? formattedInput.Substring(0, secondCommaIndex) + ",..." : formattedInput;
        }

        public async Task<ContactUs> GetById(string id)
        {
            var query = _FSContactUsRepository.Table;
            query = query.Where(x => !x.Deleted && x.Id == id);

            query = query.Select(x => new ContactUs
            {
                Id = x.Id,
                ReferenceId = x.ReferenceId,
                Active = x.Active,
                FullName = x.FullName,
                EmailAddress = x.EmailAddress,
                PhoneNo = x.PhoneNo,
                ProductOfInterest = Regex.Replace(x.ProductOfInterest, ",(\\S)", ", $1"),
                AdditonalComment = x.AdditonalComment,
                CreatedOnUtc = x.CreatedOnUtc,
                //FSReferenceByMaster = new FSReferenceByMaster
                //{
                //    Id = x.FSReferenceByMaster.Id,
                //    FullName = x.FSReferenceByMaster.FullName,
                //    EmailAddress = x.FSReferenceByMaster.EmailAddress,
                //    Designation = x.FSReferenceByMaster.Designation,
                //}
            });

            var item = await query.FirstOrDefaultAsync();
            return item;
        }

        public async Task<List<ContactUs>> GetAll()
        {
            return await _FSContactUsRepository.Table.Where(x => !x.Deleted).ToListAsync();
        }

        public void InsertContact(ContactUs entity)
        {
            _FSContactUsRepository.Insert(entity);
        }

        public void UpdateContact(ContactUs entity)
        {
            _FSContactUsRepository.Update(entity);
        }

        public void DeleteContact(ContactUs entity)
        {
            entity.Deleted = true;
            _FSContactUsRepository.Update(entity);
        }
    }
}
