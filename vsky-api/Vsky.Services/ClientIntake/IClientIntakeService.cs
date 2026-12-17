using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vsky.Core;
using Vsky.Models;

namespace Vsky.Services.ClientIntakeService
{
    public interface IClientIntakeService
    {
        IPagedList<ClientIntake> GetAllClientIntake(List<string> ServiceIds, string FirstName, string LastName,  string ServiceStatus, DateTime? dateOfBirth, string gender,
    string primaryLanguage, bool? needsTranslationSupport, string address, string city, string zipCode, string phoneNumber, string emailAddress, string sortBy, bool descending, int page = 1, int pageSize = int.MaxValue);
        Task<ClientIntake> GetById(string id);
        //Task<List<ClientIntakes>> GetAll();
        Task<List<ClientIntake>> GetAllClientIntakeslistDroDown();
        void InsertClientIntake(ClientIntake entity);
        void UpdateClientIntake(ClientIntake entity);
        void DeleteClientIntake(ClientIntake entity);
    }
}
