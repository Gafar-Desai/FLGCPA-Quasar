using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Net.Mail;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Vsky.Core;
using Vsky.Data;
using Vsky.Models;
namespace Vsky.Services.Volunteer
{
    public class VolunteerService : IVolunteerService
    {
        private readonly IRepository<Volunteers> _VolunteersRepository;
        private readonly ApplicationDbContext _context;


        public VolunteerService(
            ApplicationDbContext context,
            IRepository<Volunteers> volunteersRepository)
        {
            _context = context;
            _VolunteersRepository = volunteersRepository;
        }

        private static string GetOrderBy(string orderBy)

        {
            return orderBy;
        }

        public IPagedList<Volunteers> GetAllVolunteers(List<string> VolunteerIds,  string Phone, string Email, 
        string sortBy, bool descending, int page = 1, int pageSize = int.MaxValue)
        {
            var query = _VolunteersRepository.Table;
            query = query.Where(x => !x.Deleted);
            if (VolunteerIds != null && VolunteerIds.Any())
            {
                query = query.Where(x => VolunteerIds.Contains(x.Id));
            }


            if (!string.IsNullOrWhiteSpace(Email))
                query = query.Where(x => x.Email.Contains(Email));

            if (!string.IsNullOrWhiteSpace(Phone))
                query = query.Where(x => x.Phone == Phone);


            //sorting
            if (!string.IsNullOrWhiteSpace(sortBy))
            {
                var orderBy = $"{GetOrderBy(sortBy)} {(descending ? "desc" : "asc")}";
                query = query.OrderBy(orderBy);
            }
            else
                query = query.OrderBy(x => x.CreatedOnUtc);

            query = query.Select(x => new Volunteers
            {
                Id = x.Id,
                FirstName = x.FirstName,
                LastName = x.LastName,
                BirthDate = x.BirthDate,
                FullAddress = x.FullAddress,
                City = x.City,
                ZipCode = x.ZipCode,
                Phone = x.Phone,
                Email = x.Email,
                EmergencyContactName = x.EmergencyContactName,
                EmergencyContactRelationship = x.EmergencyContactRelationship,
                EmergencyContactPhoneNumber = x.EmergencyContactPhoneNumber,
                AvailableDaysForVolunteering = x.AvailableDaysForVolunteering,
                PreferredTime = x.PreferredTime,
                VolunteerInterest = x.VolunteerInterest,
                SkillExpTraining = x.SkillExpTraining,
                VolunteeredBeforeWithSeniors = x.VolunteeredBeforeWithSeniors,
                WillingBackgroundCheck = x.WillingBackgroundCheck,
                CreatedById = x.CreatedById,
                CreatedOnUtc = x.CreatedOnUtc,
                UpdatedById = x.UpdatedById,
                UpdatedOnUtc = x.UpdatedOnUtc,
                Active = x.Active,
                Deleted = x.Deleted,
                AdditionalAssistance = x.AdditionalAssistance,
                FutureOffering = x.FutureOffering,
                ParentName = x.ParentName,
                UserId = x.UserId,
                Status = x.Status
            });

            var list = new PagedList<Volunteers>(query, page, pageSize);

            return list;
        }

        public async Task<Volunteers> GetById(string id)
        {
            var query = _VolunteersRepository.Table;
            query = query.Where(x => !x.Deleted && x.Id == id);
            query = query.Select(x => new Volunteers
            {
                Id = x.Id,
                FirstName = x.FirstName,
                LastName = x.LastName,
                BirthDate = x.BirthDate,
                FullAddress = x.FullAddress,
                City = x.City,
                ZipCode = x.ZipCode,
                Phone = x.Phone,
                Email = x.Email,
                EmergencyContactName = x.EmergencyContactName,
                EmergencyContactRelationship = x.EmergencyContactRelationship,
                EmergencyContactPhoneNumber = x.EmergencyContactPhoneNumber,
                AvailableDaysForVolunteering = x.AvailableDaysForVolunteering,
                PreferredTime = x.PreferredTime,
                VolunteerInterest = x.VolunteerInterest,
                SkillExpTraining = x.SkillExpTraining,
                VolunteeredBeforeWithSeniors = x.VolunteeredBeforeWithSeniors,
                WillingBackgroundCheck = x.WillingBackgroundCheck,
                CreatedById = x.CreatedById,
                CreatedOnUtc = x.CreatedOnUtc,
                UpdatedById = x.UpdatedById,
                UpdatedOnUtc = x.UpdatedOnUtc,
                Active = x.Active,
                Deleted = x.Deleted,
                AdditionalAssistance = x.AdditionalAssistance,
                FutureOffering = x.FutureOffering,
                ParentName =x.ParentName,
                UserId = x.UserId,
                Status = x.Status
            });

            var item = await query.FirstOrDefaultAsync();
            return item;
        }

        public async Task<List<Volunteers>> GetAllVolunteerslistDroDown()
        {
            
            var query = _VolunteersRepository.Table.Where(x => !x.Deleted);
            query = query.Select(x => new Volunteers
            {
                Id = x.Id,
                FullName = x.FirstName + " " + x.LastName,
                FirstName = x.FirstName,
                LastName = x.LastName
               
            });
            query = query.OrderBy(m => m.FirstName);
            var list = await query.ToListAsync();
            return list;
        }

        public async Task<bool> UpdateStatusAsync(Volunteers volunteer)
        {
            _context.Volunteers.Update(volunteer);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Volunteers>> GetApprovedVolunteers()
        {
            var query = _VolunteersRepository.Table
                .Where(x => !x.Deleted && x.Status == "Approved");

            query = query.Select(x => new Volunteers
            {
                Id = x.Id,
                FirstName = x.FirstName,
                LastName = x.LastName,
                Email = x.Email,
                Phone = x.Phone,
                City = x.City,
                Status = x.Status,
                CreatedOnUtc = x.CreatedOnUtc
            });

            return await query.ToListAsync();
        }


        public void InsertVolunteers(Volunteers entity)
        {
            _VolunteersRepository.Insert(entity);
        }

        public void UpdateVolunteers(Volunteers entity)
        {
            _VolunteersRepository.Update(entity);
        }
        public void DeleteVolunteers(Volunteers entity)
        {
            entity.Deleted = true;
            _VolunteersRepository.Update(entity);
        }
    }
}
