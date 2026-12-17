using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Vsky.Api.ApiErrors;
using Vsky.Api.Models;
using Vsky.Models;
using Vsky.Services.ClientIntakeService;
using Vsky.Services.Messages;
using Vsky.Services.NEFLContactUs;
using static Vsky.Api.Models.ClientIntakeModel;
using static Vsky.Api.Models.VolunteerModels;

namespace Vsky.Api.Controllers
{
    [Route("ClientIntake")]
    [ApiController]
    public class ClientIntakeController : BaseController
    {

        //public IActionResult Index()
        //{
        //    return View();
        //}

        #region Fields
        private readonly IClientIntakeService _clientIntakeService;
        private readonly IMapper _mapper;
        private readonly IWorkflowMessageService _workflowMessageService;
        #endregion

        #region Ctor
        public ClientIntakeController(
            IClientIntakeService clientIntakeService,
            IMapper mapper,
            IWorkflowMessageService workflowMessageService)
        {
            _clientIntakeService = clientIntakeService;
            _mapper = mapper;
            _workflowMessageService = workflowMessageService;
        }
        #endregion

        [HttpPost("SaveClientIntake")]
        [AllowAnonymous]
        public async Task<IActionResult> SaveClientIntake([FromBody] ClientIntakeModel model)
        {
            try
            {
                //if (!await VerifyRecaptchaAsync(model.RecaptchaToken))
                //    return BadRequest(new { message = "reCAPTCHA validation failed." });
                if (model == null)
                {
                    return BadRequest(new { error = "Request body is null or invalid JSON" });
                }

                var Data = new ClientIntake();
                Data.Active = true;
                Data.FirstName = model.FirstName;
                Data.LastName = model.LastName;
                Data.ServiceStatus = model.ServiceStatus;
                Data.ServiceRequired = model.ServiceRequired;
                Data.OtherService = model.OtherService;
                Data.DateOfBirth = model.DateOfBirth;
                Data.Gender = model.Gender;
                Data.PrimaryLanguage = model.PrimaryLanguage;
                Data.NeedsTranslationSupport = model.NeedsTranslationSupport;
                Data.Address = model.Address;
                Data.City = model.City;
                Data.ZipCode = model.ZipCode;
                Data.PhoneNumber = model.PhoneNumber;
                Data.EmailAddress = model.EmailAddress;

                // Convert list to comma-separated string for storage
                if (model.PreferredContactMethods != null && model.PreferredContactMethods.Any())
                {
                    Data.PreferredContactMethods = string.Join(",", model.PreferredContactMethods);
                }

                Data.ServiceRequired = model.ServiceRequired != null
                   ? string.Join(",", model.ServiceRequired)
                   : null;
                Data.CreatedOnUtc = DateTime.UtcNow;


                _clientIntakeService.InsertClientIntake(Data);

                await _workflowMessageService.RequestServiceAckEmail(model.FirstName +" "+ model.LastName, model.EmailAddress);
                await _workflowMessageService.RequestServiceAdminEmail(Data);

                return Ok(new
                {
                    message = "Client saved successfully",
                    id = Data.Id
                });
            }
            catch (Exception Ex)
            {
                return BadRequest(Ex.Message);
            }
        }

        [HttpPost("GetAllClientIntakeList")]
        [Authorize(Roles = "Administrator,SuperAdmin")]
        public IActionResult GetAllClientIntakeList([FromBody]ClientIntakeModel.ClientIntakeSearchModel searchModel)
        {
            try
            {
                var MasterData = _clientIntakeService.GetAllClientIntake(ServiceIds: searchModel.ServiceIds, FirstName: searchModel.FirstName, LastName: searchModel.LastName, ServiceStatus: searchModel.ServiceStatus, dateOfBirth: searchModel.DateOfBirth, gender: searchModel.Gender,
               primaryLanguage: searchModel.PrimaryLanguage,needsTranslationSupport: searchModel.NeedsTranslationSupport,phoneNumber: searchModel.PhoneNumber, address: searchModel.Address, city: searchModel.City, zipCode: searchModel.ZipCode, emailAddress: searchModel.EmailAddress, sortBy: searchModel.SortBy, descending: searchModel.Descending, page: searchModel.Page, pageSize: searchModel.PageSize);

                var model = new ClientIntakeListModel
                {
                    Data = _mapper.Map<IList<ClientIntakeModel>>(MasterData),
                    Total = MasterData.TotalCount
                };

                return Ok(model);
            }
            catch (Exception Ex)
            {
                return BadRequest(Ex.Message);
            }
        }

        [HttpGet("GetClientIntakeById/{id}")]
        [Authorize(Roles = "Administrator,SuperAdmin")]
        public async Task<IActionResult> GetClientIntake(string id)
        {
            try
            {
                var MasterData = await _clientIntakeService.GetById(id);
                var model = _mapper.Map<ClientIntakeModel>(MasterData);
                return Ok(model);
            }
            catch (Exception Ex)
            {
                return BadRequest(Ex.Message);
            }
        }
        #region GetVolunteersListForDropdown
        // Title: GetAllClientIntakeslistDroDown
        // Description: This endpoint retrieves the details of a specific project based on its unique identifier (ID). 
        [HttpGet("dropdown/ClientIntakeslist")]
        [AllowAnonymous]

        public async Task<IActionResult> GetAllClientIntakeslistDroDown()
        {
            try
            {
                var list = await _clientIntakeService.GetAllClientIntakeslistDroDown();
                var model = _mapper.Map<List<ClientIntakeModel>>(list);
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
        public async Task<IActionResult> DeleteRequest(string id)
        {
            var entity = await _clientIntakeService.GetById(id);
            if (entity == null)
            {
                return BadRequest(new BadRequestError("No data found with the specified id."));
            }
            _clientIntakeService.DeleteClientIntake(entity);
            return NoContent();
        }
    }
}
