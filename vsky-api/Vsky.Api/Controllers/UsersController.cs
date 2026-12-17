using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Vsky.Api.ApiErrors;
using Vsky.Api.Extensions;
using Vsky.Api.Models;
using Vsky.Data;
using Vsky.Models;
using Vsky.Services.Sitess;
using Vsky.Services.Messages;
using Vsky.Services.Subscriptions;
using Vsky.Services.Users;
using System.Data;

namespace Vsky.Api.Controllers
{
    [Route("users")]
    [Authorize(Roles = Roles.Administrator + "," + Roles.SuperAdmin)]
    public class UsersController : BaseController
    {
        #region Fields

        private readonly IMapper _mapper;
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly IWorkflowMessageService _workflowMessageService;
        private readonly IUserService _userService;
        private readonly ISiteService _siteService;
        private readonly ISubscriptionService _subscriptionPlanService;

        #endregion

        #region Ctor

        public UsersController(IMapper mapper, ApplicationDbContext db, UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager,
            IWorkflowMessageService workflowMessageService, IUserService userService, ISiteService SiteService, ISubscriptionService subscriptionPlanService)
        {
            _mapper = mapper;
            _db = db;
            _userManager = userManager;
            _roleManager = roleManager;
            _workflowMessageService = workflowMessageService;
            _userService = userService;
            _siteService = SiteService;
            _subscriptionPlanService = subscriptionPlanService;
        }

        #endregion

        #region Methods

        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var loggedUserId = User.GetLoggedInUserId<string>();
            var loggedUser = _db.Users.Where(x => x.Id == loggedUserId).FirstOrDefault();
            var query = _userManager.Users.Where(x => !x.Deleted && x.UserRoles.Any(m => m.Role.Name != "SuperAdmin"));

            //query = query.OrderBy(x => x.FirstName);

            query = query.Select(x => new ApplicationUser
            {
                Id = x.Id,
                UserName = x.UserName,
                //FirstName = x.FirstName,
                //LastName = x.LastName,
                Active = x.Active,
                Email = x.Email,
                PhoneNumber = x.PhoneNumber,
                //CompanyId = x.CompanyId,
                UserRoles = x.UserRoles.Select(mapping => new ApplicationUserRole
                {
                    Role = mapping.Role
                }).ToList()
            });

            var list = await query.ToListAsync();

            var model = _mapper.Map<IList<UserModel>>(list);

            return Ok(model);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null || user.Deleted)
            {
                return BadRequest(new BadRequestError("No user was found with the specified id."));
            }

            var roleNames = await _userManager.GetRolesAsync(user);
            var model = _mapper.Map<UserModel>(user);
            model.RoleIds = _roleManager.Roles.Where(x => roleNames.AsEnumerable().Contains(x.Name)).Select(m => m.Id)?.ToArray();
            
            return Ok(model);
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser(UserModel model)
        {
            if (ModelState.IsValid)
            {
                var user = _mapper.Map<ApplicationUser>(model);

                //if (!string.IsNullOrWhiteSpace(user.CompanyId))
                //{
                //    var company = await _siteService.GetById(user.CompanyId);

                //    var companyUser = _db.Users.Where(x => x.CompanyId == user.CompanyId).ToList();

                //    var subscriptionPlan = await _subscriptionPlanService.GetById(company.SubscriptionPlanId);

                //    if (companyUser.Count >= subscriptionPlan.MaxUsersAllowed)
                //    {
                //        return BadRequest(new BadRequestError("Please change your plan.your limit is reached"));
                //    }
                //}

                var exists = await _userManager.Users.AnyAsync(x => x.UserName == model.Username && !x.Deleted);

                if (exists)
                {
                    return BadRequest(new BadRequestError("Username already exists. Please try a different one."));
                }

                if (_userManager.Options.User.RequireUniqueEmail)
                {
                    exists = await _userManager.Users.AnyAsync(x => x.Email == model.Email && !x.Deleted);

                    if (exists)
                    {
                        return BadRequest(new BadRequestError("Email already exists. Please try a different one."));
                    }
                }

                user.Id = Guid.NewGuid().ToString();
                user.EmailConfirmed = true;
                user.PhoneNumberConfirmed = true;
                user.TwoFactorEnabled = false;
                user.UpdatedById = User.GetLoggedInUserId<string>();
                user.UpdatedOnUtc = DateTime.UtcNow;

                var password = _userService.GeneratePassword();

                var result = await _userManager.CreateAsync(user, password);

                if (result.Succeeded)
                {
                    foreach(var items in model.RoleIds)
                    {
                        var role = await _roleManager.FindByIdAsync(items);

                        if (role != null)
                        {
                            await _userManager.AddToRoleAsync(user, role.Name);
                        }
                        else
                        {
                            role = await _roleManager.FindByNameAsync(Roles.Employee);

                            await _userManager.AddToRoleAsync(user, role.Name);
                        }
                    }

                    var userrole = await _roleManager.FindByNameAsync(Roles.Employee);

                    await _userManager.AddToRoleAsync(user, userrole.Name);


                    // send a mail to the user with the username and temp password
                    await _workflowMessageService.SendWelcomeEmail(user, password);

                    return Ok(new { password });
                }
                else
                {
                    return InternalServerError(result.Errors);
                }
            }

            return ModelStateError(ModelState);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(string id, UserModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByIdAsync(id);

                if (user == null || user.Deleted)
                {
                    return BadRequest(new BadRequestError("No user was found with the specified id."));
                }

                user = _mapper.Map(model, user);

                user.UpdatedById = User.GetLoggedInUserId<string>();
                user.UpdatedOnUtc = DateTime.UtcNow;

                var result = await _userManager.UpdateAsync(user);

                if (result.Succeeded)
                {
                    var roleNames = await _userManager.GetRolesAsync(user);
                    foreach(var roleName in roleNames)
                    {
                        await _userManager.RemoveFromRoleAsync(user, roleName);
                    }

                    foreach (var items in model.RoleIds)
                    {
                        var role = await _roleManager.FindByIdAsync(items);
                        if (role != null)
                        {
                            await _userManager.AddToRoleAsync(user, role.Name);
                        }
                    }
                    return NoContent();
                }
                else
                {
                    return InternalServerError(result.Errors);
                }
            }

            return ModelStateError(ModelState);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null || user.Deleted)
            {
                return BadRequest(new BadRequestError("No user was found with the specified id."));
            }

            user.Deleted = true;
            user.Active = false;

            user.UpdatedById = User.GetLoggedInUserId<string>();
            user.UpdatedOnUtc = DateTime.UtcNow;

            var userCount = _userManager.Users.Count(x => x.UserName.StartsWith(user.UserName + "_deleted"));
            var emailCount = _userManager.Users.Count(x => x.Email.StartsWith(user.Email + "_deleted"));

            // update username, email
            user.UserName += "_deleted_" + userCount;
            user.Email += "_deleted_" + emailCount;

            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                return NoContent();
            }
            else
            {
                return InternalServerError(result.Errors);
            }
        }

        [HttpPost("{id}/reset-password")]
        public async Task<IActionResult> ResetPassword(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null || user.Deleted)
            {
                return BadRequest(new BadRequestError("No user was found with the specified id."));
            }

            var password = _userService.GeneratePassword();

            var code = await _userManager.GeneratePasswordResetTokenAsync(user);

            var result = await _userManager.ResetPasswordAsync(user, code, password);

            if (result.Succeeded)
            {
                await _workflowMessageService.SendResetPasswordEmail(user, password);

                return Ok(new { password });
            }
            else
            {
                return InternalServerError(result.Errors);
            }
        }

        #endregion
    }
}