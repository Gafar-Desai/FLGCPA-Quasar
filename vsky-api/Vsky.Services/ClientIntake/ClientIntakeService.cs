using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Net.Mail;
using System.Numerics;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Vsky.Core;
using Vsky.Data;
using Vsky.Models;
namespace Vsky.Services.ClientIntakeService
{
    public class ClientIntakeService : IClientIntakeService
    {
        private readonly IRepository<ClientIntake> _ClientIntakesRepository;


        public ClientIntakeService(IRepository<ClientIntake> clientIntakesRepository)
        {
            _ClientIntakesRepository = clientIntakesRepository;
        }
        private static string GetOrderBy(string orderBy)

        {
            return orderBy;
        }

        public IPagedList<ClientIntake> GetAllClientIntake(List<string> ServiceIds, string FirstName, string LastName, string ServiceStatus, DateTime? dateOfBirth ,string gender ,
    string primaryLanguage ,bool? needsTranslationSupport ,string address, string city, string zipCode, string phoneNumber ,string emailAddress , string sortBy, bool descending, int page = 1, int pageSize = int.MaxValue)
        {
            var query = _ClientIntakesRepository.Table;

            // global filter
            query = query.Where(x => !x.Deleted);

            // custom filter


            //if (!string.IsNullOrWhiteSpace(ServiceId))
            //    query = query.Where(x => x.ServiceId == ServiceId);

            if (ServiceIds != null && ServiceIds.Any())
            {
                query = query.Where(x => ServiceIds.Contains(x.Id));
            }

            if (!string.IsNullOrWhiteSpace(FirstName))
                query = query.Where(x => x.FirstName.Contains(FirstName));

            if (!string.IsNullOrWhiteSpace(ServiceStatus))
                query = query.Where(x => x.ServiceStatus.Contains(ServiceStatus));

            if (dateOfBirth.HasValue)
                query = query.Where(x => x.DateOfBirth == dateOfBirth.Value);

            if (!string.IsNullOrWhiteSpace(gender))
                query = query.Where(x => x.Gender == gender);

            if (!string.IsNullOrWhiteSpace(primaryLanguage))
                query = query.Where(x => x.PrimaryLanguage.Contains(primaryLanguage));

            if (needsTranslationSupport.HasValue)
                query = query.Where(x => x.NeedsTranslationSupport == needsTranslationSupport.Value);

            if (!string.IsNullOrWhiteSpace(address))
                query = query.Where(x => x.Address.Contains(address));

            if (!string.IsNullOrWhiteSpace(phoneNumber))
                query = query.Where(x => x.PhoneNumber.Contains(phoneNumber));

            if (!string.IsNullOrWhiteSpace(emailAddress))
                query = query.Where(x => x.EmailAddress.Contains(emailAddress));


            //sorting
            if (!string.IsNullOrWhiteSpace(sortBy))
            {
                var orderBy = $"{GetOrderBy(sortBy)} {(descending ? "desc" : "asc")}";
                query = query.OrderBy(orderBy);
            }
            else
                query = query.OrderBy(x => x.CreatedOnUtc);

            query = query.Select(x => new ClientIntake
            {
                Id = x.Id,
                ServiceId = x.ServiceId,
                FirstName = x.FirstName,
                LastName = x.LastName,
                ServiceStatus = x.ServiceStatus,
                DateOfBirth = x.DateOfBirth,
                Gender = x.Gender,
                PrimaryLanguage = x.PrimaryLanguage,
                NeedsTranslationSupport = x.NeedsTranslationSupport,
                Address = x.Address,
                City = x.City,
                ZipCode = x.ZipCode,
                PhoneNumber = x.PhoneNumber,
                EmailAddress = x.EmailAddress,
                PreferredContactMethods = x.PreferredContactMethods,
                ServiceRequired = x.ServiceRequired,
                OtherService = x.OtherService,
                CreatedById = x.CreatedById,
                CreatedOnUtc = x.CreatedOnUtc,
                UpdatedById = x.UpdatedById,
                UpdatedOnUtc = x.UpdatedOnUtc,
                Active = x.Active,
                Deleted = x.Deleted,

            });

            var list = new PagedList<ClientIntake>(query, page, pageSize);

            return list;
        }

        public async Task<List<ClientIntake>> GetAllClientIntakeslistDroDown()
        {

            var query = _ClientIntakesRepository.Table.Where(x => !x.Deleted);
            query = query.Select(x => new ClientIntake
            {
                Id = x.Id,



               // FullName = x.FirstName + " " + x.LastName,
                FirstName = x.FirstName,
                LastName = x.LastName

            });
            query = query.OrderBy(m => m.FirstName);
            var list = await query.ToListAsync();
            return list;
        }


        public async Task<ClientIntake> GetById(string id)
        {
            var query = _ClientIntakesRepository.Table;
            query = query.Where(x => !x.Deleted && x.Id == id);
            query = query.Select(x => new ClientIntake
            {
                Id = x.Id,
                ServiceId = x.ServiceId,
                FirstName = x.FirstName,
                LastName = x.LastName,
                ServiceStatus = x.ServiceStatus,
                DateOfBirth = x.DateOfBirth,
                Gender = x.Gender,
                PrimaryLanguage = x.PrimaryLanguage,
                NeedsTranslationSupport = x.NeedsTranslationSupport,
                Address = x.Address,
                City = x.City,
                ZipCode = x.ZipCode,
                PhoneNumber = x.PhoneNumber,
                EmailAddress = x.EmailAddress,
                PreferredContactMethods = x.PreferredContactMethods,
                ServiceRequired = x.ServiceRequired,
                OtherService = x.OtherService,
                CreatedById = x.CreatedById,
                CreatedOnUtc = x.CreatedOnUtc,
                UpdatedById = x.UpdatedById,
                UpdatedOnUtc = x.UpdatedOnUtc,
                Active = x.Active,
                Deleted = x.Deleted,

            });
            var item = await query.FirstOrDefaultAsync();
            return item;
        }

        //public async Task<List<ClientIntakes>> GetAll()
        //{
        //    return await _ClientIntakesRepository.Table.Where(x => !x.Deleted).ToListAsync();
        //}

        public void InsertClientIntake(ClientIntake entity)
        {
            _ClientIntakesRepository.Insert(entity);
        }

        public void UpdateClientIntake(ClientIntake entity)
        {
            _ClientIntakesRepository.Update(entity);
        }

        public void DeleteClientIntake(ClientIntake entity)
        {
            entity.Deleted = true;
            _ClientIntakesRepository.Update(entity);
        }

      
    }
}
