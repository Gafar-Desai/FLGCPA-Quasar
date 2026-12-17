using System.Collections.Generic;
using System.Threading.Tasks;
using Vsky.Models;

namespace Vsky.Services.Users
{
    public interface IUserService
    {
        //Task<string> GetUserInitialAsync();

        Task<IList<ApplicationUser>> GetAdminUsersAsync();

        Task<IList<ApplicationUser>> GetUsersAsync();

        //Task<string> GetUserFullNameAsync(ApplicationUser user);

        string GeneratePassword();
    }
}