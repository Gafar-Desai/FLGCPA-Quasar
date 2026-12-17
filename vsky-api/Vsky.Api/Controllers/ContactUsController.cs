using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Vsky.Api.Models;
using Vsky.Models;
using Vsky.Services.NEFLContactUs;
using Vsky.Services.Messages;

namespace Vsky.Api.Controllers
{
    [Route("contactus")]
    [ApiController]
    public class ContactUsController : BaseController
    {
        #region Fields
        private readonly IContactUsService _fSContactUsService;
        private readonly IMapper _mapper;
        private readonly IWorkflowMessageService _workflowMessageService;
        #endregion

        #region Ctor
        public ContactUsController(
            IContactUsService fSContactUsService, 
            IMapper mapper,
            IWorkflowMessageService workflowMessageService)
        {
            _fSContactUsService = fSContactUsService;
            _mapper = mapper;
            _workflowMessageService = workflowMessageService;
        }
        #endregion

        //[HttpGet("Index")]
        //[AllowAnonymous]
        //public async Task<IActionResult> Index(string ReferenceId = null)
        //{
        //    try
        //    {
        //        var model = new ContactUsModel();

        //        //if (!string.IsNullOrEmpty(ReferenceId))
        //        //{
        //        //    var Data = await _fSReferenceByMasterService.GetById(ReferenceId);
        //        //    if (Data != null)
        //        //    {
        //        //        model.FSReferenceByMaster.Id = ReferenceId;
        //        //        model.FSReferenceByMaster.FullName = Data.FullName;
        //        //        model.FSReferenceByMaster.Designation = Data.Designation;

        //        //        Data.VisitedCount++;
        //        //        Data.UpdatedOnUtc = DateTime.UtcNow;
        //        //        _fSReferenceByMasterService.UpdateReference(Data);
        //        //    }
        //        //}

        //        return Ok(model);
        //    }
        //    catch (Exception Ex)
        //    {
        //        return BadRequest(Ex.Message);
        //    }
        //}

        [HttpPost("savecontactus")]
        [AllowAnonymous]
        public async Task<IActionResult> SaveContactUs(ContactUsModel model)
        {
            try
            {
                if (!await VerifyRecaptchaAsync(model.RecaptchaToken))
                    return BadRequest(new { message = "reCAPTCHA validation failed." });

                var Data = new ContactUs();
                Data.Active = true;
                Data.FullName = model.FullName;
                Data.EmailAddress = model.EmailAddress;
                Data.PhoneNo = model.PhoneNo;
                Data.ProductOfInterest = string.Join(',', model.ProductOfInterestArray);
                Data.AdditonalComment = model.AdditonalComment;
                Data.CreatedOnUtc = DateTime.UtcNow;

                //if(!string.IsNullOrEmpty(model.FSReferenceByMaster.Id))
                //    Data.ReferenceId = model.FSReferenceByMaster.Id;

                //_fSContactUsService.InsertContact(Data);

                //// email notification
                //if (!string.IsNullOrEmpty(model.FSReferenceByMaster.Id))
                //{
                //    Data.FSReferenceByMaster = new FSReferenceByMaster();
                //    Data.FSReferenceByMaster.Id = model.FSReferenceByMaster.Id;
                //    Data.FSReferenceByMaster.FullName = model.FSReferenceByMaster.FullName;
                //}

                // send email to admin
                // Get the request's full URL
                var request = HttpContext.Request;
                bool IsLive = request.Host.Host == "api.falconsolutions.us" ? true : false;
                await _workflowMessageService.ContactUsAdminEmail(Data, IsLive);

                return Ok(model);
            }
            catch (Exception Ex)
            {
                return BadRequest(Ex.Message);
            }
        }

        //[HttpGet("GetReferenceMasterListWithCount")]
      
        //public async Task<IActionResult> GetReferenceMasterListWithCount()
        //{
        //    try
        //    {
        //        var List = new List<VistedSubmitedCountModel>();
        //        var ContactData = await _fSContactUsService.GetAll();
        //        var MasterData = await _fSReferenceByMasterService.GetAllReferenceMastList();
                
        //        foreach (var item in MasterData)
        //        {
        //            var Ref = new VistedSubmitedCountModel();
        //            Ref.Id = item.Id;
        //            Ref.FullName = item.FullName;
        //            Ref.Designation = item.Designation;
        //            Ref.VisitedCount = item.VisitedCount;
        //            Ref.SubmittedCount = ContactData.Where(m => m.ReferenceId == item.Id).Count();

        //            List.Add(Ref);
        //        }

        //        //var model = _mapper.Map<IList<FSReferenceByMaster>>(MasterData);
        //        return Ok(List);
        //    }
        //    catch (Exception Ex)
        //    {
        //        return BadRequest(Ex.Message);
        //    }
        //}

        [HttpPost("GetAllContactList")]
       
        public IActionResult GetAllContactList(FSContactUsSearchModel searchModel)
        {
            try
            {
                var MasterData = _fSContactUsService.GetAllFSContactUs(ReferenceId: searchModel.ReferenceId, Active: false, FullName: searchModel.FullName, EmailAddress: searchModel.EmailAddress, PhoneNo: searchModel.PhoneNo, ProductOfInterest: searchModel.ProductOfInterest, AdditonalComment: searchModel.AdditonalComment, sortBy: searchModel.SortBy, descending: searchModel.Descending, page: searchModel.Page, pageSize: searchModel.PageSize);

                var model = new FSContactUsListModel
                {
                    Data = _mapper.Map<IList<ContactUsModel>>(MasterData),
                    Total = MasterData.TotalCount
                };

                return Ok(model);
            }
            catch (Exception Ex)
            {
                return BadRequest(Ex.Message);
            }
        }

        [HttpGet("GetContactUs")]
        
        public async Task<IActionResult> GetContactUs(string ContactUsId = "")
        {
            try
            {
                var MasterData = await _fSContactUsService.GetById(ContactUsId);
                var model = _mapper.Map<ContactUsModel>(MasterData);
                return Ok(model);
            }
            catch (Exception Ex)
            {
                return BadRequest(Ex.Message);
            }
        }
        
        //[HttpGet("GetReferenceNameSelectList")]
        
        //public async Task<IActionResult> GetReferenceNameSelectList()
        //{
        //    try
        //    {
        //        var SelectList = await _fSReferenceByMasterService.GetReferenceNameSelectList();
        //        return Ok(SelectList);
        //    }
        //    catch (Exception Ex)
        //    {
        //        return BadRequest(Ex.Message);
        //    }
        //}

        private async Task<bool> VerifyRecaptchaAsync(string token)
        {
            var secret = "6LeHJ2YrAAAAABYt2aKnue-0TBHv-bfUXxYWYNWr"; // Get from Google reCAPTCHA admin
            using var client = new HttpClient();
            var response = await client.PostAsync(
                $"https://www.google.com/recaptcha/api/siteverify?secret={secret}&response={token}",
                null
            );

            if (!response.IsSuccessStatusCode)
                return false;

            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<RecaptchaResponse>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return result?.Success ?? false;
        }

        private class RecaptchaResponse
        {
            public bool Success { get; set; }
            public List<string> ErrorCodes { get; set; }
        }
    }
}
