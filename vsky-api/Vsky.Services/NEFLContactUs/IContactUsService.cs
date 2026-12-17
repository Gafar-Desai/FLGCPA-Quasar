using System.Collections.Generic;
using System.Threading.Tasks;
using Vsky.Core;
using Vsky.Models;

namespace Vsky.Services.NEFLContactUs
{
    public interface IContactUsService
    {
        IPagedList<ContactUs> GetAllFSContactUs(string ReferenceId, bool Active, string FullName, string EmailAddress, string PhoneNo, string ProductOfInterest, string AdditonalComment, string sortBy, bool descending, int page = 1, int pageSize = int.MaxValue);
        Task<ContactUs> GetById(string id);
        Task<List<ContactUs>> GetAll();
        void InsertContact(ContactUs entity);
        void UpdateContact(ContactUs entity);
        void DeleteContact(ContactUs entity);
    }
}
