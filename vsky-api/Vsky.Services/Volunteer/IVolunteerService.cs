using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vsky.Core;
using Vsky.Models;

namespace Vsky.Services.Volunteer
{
    public interface IVolunteerService
    {
        IPagedList<Volunteers> GetAllVolunteers(List<string> VolunteerIds, string Phone, string Email, string sortBy, bool descending, int page = 1, int pageSize = int.MaxValue);
        Task<Volunteers> GetById(string id);
        //Task<List<Volunteers>> GetAll();
        Task<List<Volunteers>> GetAllVolunteerslistDroDown();
        Task<bool> UpdateStatusAsync(Volunteers volunteer);
        Task<List<Volunteers>> GetApprovedVolunteers();
        //Task<bool> ApproveVolunteerAndCreateUserAsync(string volunteerId);

        void InsertVolunteers(Volunteers entity);
        void UpdateVolunteers(Volunteers entity);
        void DeleteVolunteers(Volunteers entity);
        

    }
}
