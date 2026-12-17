using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Vsky.Api.ApiErrors;
using Vsky.Api.Extensions;
using Vsky.Api.Models;
using Vsky.Data;
using Vsky.Models;
using Vsky.Services.NEFLContactUs;
using Vsky.Services.Logging;
using Vsky.Services.Messages;
using Vsky.Services.Volunteer;
using static Vsky.Api.Models.VolunteerModels;
namespace Vsky.Api.Controllers
{
    [Route("Volunteer")]
    public class VolunteerController : BaseController
    {
        #region Feilds
        private readonly IVolunteerService _volunteerService;
        private readonly IMapper _mapper;
        private readonly IWorkflowMessageService _workflowMessageService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;

        #endregion

        #region Ctor
        public VolunteerController(
            IVolunteerService volunteerService,
            IMapper mapper,
            IWorkflowMessageService workflowMessageService,
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager
        )

        {
            _volunteerService = volunteerService;
            _mapper = mapper;
            _workflowMessageService = workflowMessageService;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        #endregion


        [AllowAnonymous]
        [HttpPost("Savevolunteer")]
        public async Task<IActionResult> Savevolunteer(VolunteerModels model)
        {

            try
            {
                if (model == null)
                {
                    return BadRequest(new { error = "Request body is null or invalid JSON" });
                }

                var volunteer = new Volunteers();
                volunteer.Active = true;
                volunteer.FirstName = model.FirstName;
                volunteer.LastName = model.LastName;
                volunteer.BirthDate = model.BirthDate;
                volunteer.FullAddress = model.FullAddress;
                volunteer.City = model.City;
                volunteer.ZipCode = model.ZipCode;
                volunteer.Phone = model.Phone;
                volunteer.Email = model.Email;
                volunteer.EmergencyContactName = model.EmergencyContactName;
                volunteer.EmergencyContactRelationship = model.EmergencyContactRelationship;
                volunteer.EmergencyContactPhoneNumber = model.EmergencyContactPhoneNumber;
                volunteer.AvailableDaysForVolunteering = model.AvailableDaysForVolunteering != null
                ? string.Join(",", model.AvailableDaysForVolunteering)
                : null;

                volunteer.PreferredTime = model.PreferredTime != null
                    ? string.Join(",", model.PreferredTime)
                    : null;

                volunteer.VolunteerInterest = model.VolunteerInterest != null
                    ? string.Join(",", model.VolunteerInterest)
                    : null;

                volunteer.AdditionalAssistance = model.AdditionalAssistance;

                volunteer.FutureOffering = model.FutureOffering;

                volunteer.ParentName = model.ParentName;


                volunteer.SkillExpTraining = model.SkillExpTraining;
                volunteer.VolunteeredBeforeWithSeniors = model.VolunteeredBeforeWithSeniors;
                volunteer.WillingBackgroundCheck = model.WillingBackgroundCheck;

                volunteer.CreatedOnUtc = DateTime.UtcNow;
                volunteer.Status = string.IsNullOrEmpty(model.Status) ? "Pending" : model.Status;

                _volunteerService.InsertVolunteers(volunteer);

                var fullName = model.FirstName + " " + model.LastName;
                await _workflowMessageService.VolunteerAckEmail(fullName,model.Email);
                await _workflowMessageService.VolunteerAdminEmail(volunteer);


                return Ok(new
                {
                    message = "Volunteer saved successfully",
                    id = volunteer.Id,
                });

            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Internal server error",
                    details = ex.Message
                });
            }
        }

        [HttpPost("GetAllVolunteerList")]
        [Authorize(Roles = "Administrator,SuperAdmin")]
        public IActionResult GetAllVolunteerList([FromBody] VolunteerModels.VolunteerSearchModel searchModel)
    {
            try
            {
                var MasterData = _volunteerService.GetAllVolunteers(VolunteerIds: searchModel.VolunteerIds,  Phone: searchModel.Phone,
                    Email: searchModel.Email, sortBy: searchModel.SortBy, descending: searchModel.Descending, page: searchModel.Page, pageSize: searchModel.PageSize);

                var model = new VolunteerListModel
                {
                    Data = _mapper.Map<IList<VolunteerModels>>(MasterData),
                    Total = MasterData.TotalCount
                };

                return Ok(model);
            }
            catch (Exception Ex)
            {
                return BadRequest(Ex.Message);
            }
        }

        [HttpGet("GetVolunteerById/{Id}")]
        [Authorize(Roles = "Administrator,SuperAdmin")]

        public async Task<IActionResult> GetVolunteer(string id)
        {
            try
            {
                var MasterData = await _volunteerService.GetById(id);
                var model = _mapper.Map<VolunteerModels>(MasterData);
                return Ok(model);
            }
            catch (Exception Ex)
            {
                return BadRequest(Ex.Message);
            }
        }
        #region GetVolunteersListForDropdown
        // Title: GetCustomerListForDropdown
        // Description: This endpoint retrieves the details of a specific project based on its unique identifier (ID). 
        [HttpGet("dropdown/Volunteerslist")]
        public async Task<IActionResult> GetAllVolunteerslistDroDown()
        {
            try
            {
                var list = await _volunteerService.GetAllVolunteerslistDroDown();
                var model = _mapper.Map<List<VolunteerModels>>(list);
                return Ok(model);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion

        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrator,SuperAdmin")]
        public async Task<IActionResult> DeleteVolunteer(string id)
        {
            var entity = await _volunteerService.GetById(id);
            if (entity == null)
            {
                return BadRequest(new BadRequestError("No data found with the specified id."));
            }
            _volunteerService.DeleteVolunteers(entity);
            return NoContent();
        }

        private static string GenerateVolunteerPassword()
        {
            const string lower = "abcdefghijklmnopqrstuvwxyz";
            const string upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string digits = "0123456789";
            const string symbols = "!@#$%^&*";

            var random = new Random();

            string password =
                $"{lower[random.Next(lower.Length)]}" +
                $"{upper[random.Next(upper.Length)]}" +
                $"{digits[random.Next(digits.Length)]}" +
                $"{symbols[random.Next(symbols.Length)]}";

            // fill remaining chars
            string all = lower + upper + digits + symbols;
            while (password.Length < 10)
                password += all[random.Next(all.Length)];

            return password;
        }


        [HttpPost("UpdateStatus")]
        [Authorize(Roles = "Administrator,SuperAdmin")]
        public async Task<IActionResult> UpdateStatus([FromBody] UpdateStatus dto)
        {
            try
            {
                if (dto == null || string.IsNullOrEmpty(dto.Id))
                    return BadRequest(new { message = "Invalid request" });

                var volunteer = await _volunteerService.GetById(dto.Id);
                if (volunteer == null)
                    return BadRequest(new { message = "Volunteer not found" });

                var oldStatus = volunteer.Status;

                if (oldStatus == dto.Status)
                    return Ok(new { message = "Status unchanged" });

                if (dto.Status == "Approved" && string.IsNullOrEmpty(volunteer.UserId))
                {
                    var existingUser = await _userManager.FindByEmailAsync(volunteer.Email);
                    if (existingUser != null)
                    {
                        return BadRequest(new
                        {
                            message = "This email is already registered. Volunteer cannot be approved."
                        });
                    }
                }

                volunteer.Status = dto.Status;
                volunteer.UpdatedOnUtc = DateTime.UtcNow;
                _volunteerService.UpdateVolunteers(volunteer);

                if (dto.Status == "Approved" && string.IsNullOrEmpty(volunteer.UserId))
                {
                    string password = GenerateVolunteerPassword();

                    var user = new ApplicationUser
                    {
                        UserName = volunteer.Email,
                        Email = volunteer.Email,
                        EmailConfirmed = true,
                        CreatedOnUtc = DateTime.UtcNow,
                        Active = true
                    };

                    var result = await _userManager.CreateAsync(user, password);
                    if (!result.Succeeded)
                        return StatusCode(500, new { message = "User creation failed", errors = result.Errors });

                    if (await _roleManager.RoleExistsAsync("Volunteer"))
                        await _userManager.AddToRoleAsync(user, "Volunteer");

                    volunteer.UserId = user.Id;
                    _volunteerService.UpdateVolunteers(volunteer);

                    await _workflowMessageService.SendVolunteerCredentialsAsync(
                        volunteer.Email,
                        volunteer.Email,
                        password
                    );
                }


                if (dto.Status == "Not Approved")
                {
                    await _workflowMessageService.SendVolunteerNotApprovedEmail(
                        $"{volunteer.FirstName} {volunteer.LastName}",
                        volunteer.Email
                    );
                }

                if (dto.Status == "Terminated")
                {
                    await _workflowMessageService.SendVolunteerTerminatedEmail(
                        $"{volunteer.FirstName} {volunteer.LastName}",
                        volunteer.Email
                    );
                }


                return Ok(new { message = "Status updated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }


        [HttpGet("GetApprovedVolunteers")]
        [Authorize(Roles = "Administrator,SuperAdmin")]
        public IActionResult GetApprovedVolunteers()
        {
            try
            {
                var approved = _volunteerService
                    .GetAllVolunteers(
                        VolunteerIds: new List<string>(),
                        Phone: null,
                        Email: null,
                        sortBy: "createdOnUtc",
                        descending: true,   
                        page: 1,
                        pageSize: int.MaxValue)
                    .Where(x => x.Status == "Approved")
                    .ToList();

                return Ok(approved);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
