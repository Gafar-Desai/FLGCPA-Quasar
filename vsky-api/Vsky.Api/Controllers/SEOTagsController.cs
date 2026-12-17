using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Vsky.Api.ApiErrors;
using Vsky.Api.Extensions;
using Vsky.Api.Models;
using Vsky.Data;
using Vsky.Models;
using Vsky.Services.SEOTags;
using static Vsky.Api.Models.SEOTagModel;

namespace Vsky.Api.Controllers
{
    [Route("seotags")]
    public class SEOTagsController : BaseController
    {
        #region Fields

        private readonly IMapper _mapper;
        private readonly ISEOTagService _seoTagService;
        private readonly ApplicationDbContext _db;

        #endregion

        #region Ctor

        public SEOTagsController(IMapper mapper, ISEOTagService seoTagService, ApplicationDbContext db)
        {
            _mapper = mapper;
            _seoTagService = seoTagService;
            _db = db;
        }


        #endregion

        #region Methods

        [HttpGet]
        [AllowAnonymous]
        public IActionResult GetAllSEOTags([FromQuery] SEOTagSearchModel searchModel)
        {
            var list = _seoTagService.GetAllSEOTags(searchModel.Title, searchModel.SortBy, searchModel.Descending, searchModel.Page, searchModel.PageSize);

            var model = new SEOTagListModel
            {
                Data = _mapper.Map<IList<SEOTagModel>>(list),
                Total = list.TotalCount
            };

            return Ok(model);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetSEOTagsId(string id)
        {
            var entity = await _seoTagService.GetById(id);

            if (entity == null)
            {
                return BadRequest(new BadRequestError("No seotag found with the specified id."));
            }

            var model = _mapper.Map<SEOTagModel>(entity);

            return Ok(model);
        }

        [HttpPost]
        public IActionResult CreateSEOTag(SEOTagModel model)
        {
            if (ModelState.IsValid)
            {
                var exists = _db.SEOTags.Any(x => x.PageURL == model.PageURL && !x.Deleted);

                if (exists)
                {
                    return BadRequest(new BadRequestError("PageURL already exists."));
                }

                var entity = _mapper.Map<SEOTag>(model);

                entity.CreatedById = User.GetLoggedInUserId<string>();
                entity.CreatedOnUtc = DateTime.UtcNow;

                _seoTagService.InsertSEOTag(entity);

                return NoContent();
            }

            return ModelStateError(ModelState);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSEOTag(string id, SEOTagModel model)
        {
            if (ModelState.IsValid)
            {
                var exists = _db.SEOTags.Any(x => x.PageURL == model.PageURL && !x.Deleted && x.Id != id);

                if (exists)
                {
                    return BadRequest(new BadRequestError("PageURL already exists."));
                }

                var entity = await _seoTagService.GetById(id);

                if (entity == null)
                {
                    return BadRequest(new BadRequestError("No seotag found with the specified id."));
                }

                entity = _mapper.Map(model, entity);

                entity.UpdatedById = User.GetLoggedInUserId<string>();
                entity.UpdatedOnUtc = DateTime.UtcNow;

                _seoTagService.UpdateSEOTag(entity);

                return NoContent();
            }

            return ModelStateError(ModelState);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSEOTag(string id)
        {
            var entity = await _seoTagService.GetById(id);

            if (entity == null)
            {
                return BadRequest(new BadRequestError("No seotag found with the specified id."));
            }

            _seoTagService.DeleteSEOTag(entity);

            return NoContent();
        }

        [HttpPost("byurl/{**url}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetSEOTagsByURL(string url)
        {
           
                var pageURL = WebUtility.UrlDecode(url);

                var entity = await _seoTagService.GetByURL(pageURL);

                if (entity == null)
                {
                    return Ok();
                }

                var model = _mapper.Map<SEOTagModel>(entity);

                return Ok(model);
          
        }

        #endregion
    }
}