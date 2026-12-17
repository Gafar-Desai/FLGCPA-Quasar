using System.Collections.Generic;
using System.Linq;
using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Vsky.Api.ApiErrors;
using Vsky.Api.Extensions;
using Vsky.Api.Models;
using Vsky.Models;
using Vsky.Services.Logging;
using AutoMapper;
using Vsky.Data;

namespace Vsky.Api.Controllers
{
    [Route("roles")]
    [AllowAnonymous]
    public class RolesController : BaseController
    {
        #region Fields
        private readonly IMapper _mapper;
        private readonly ApplicationDbContext _db;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        #endregion

        #region Ctor

        public RolesController(IMapper mapper,
            ApplicationDbContext db,
            RoleManager<ApplicationRole> roleManager
            )
        {
            _mapper = mapper;
            _db = db;
            _roleManager = roleManager;
        }
        #endregion

        #region Methods

        [HttpGet]
        public IActionResult GetAllRoles()
        {
            var loggedUserId = User.GetLoggedInUserId<string>();
            var loggedUser = _db.Users.Where(x => x.Id == loggedUserId).FirstOrDefault();

            var list = _roleManager.Roles.ToList();

            var model = new RoleModel
            {
                Data = _mapper.Map<IList<RoleModel>>(list),
                Total = list.Count()
            };

            return Ok(model);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetRoleById(string id)
        {
            var entity = await _roleManager.FindByIdAsync(id);

            if (entity == null)
            {
                return BadRequest(new BadRequestError("No role found with the specified id."));
            }

            var model = _mapper.Map<RoleModel>(entity);

            return Ok(model);
        }

        [HttpPost]
        public async Task<IActionResult> CreateRole(RoleModel model)
        {
            var exists = _db.Roles.Any(x => x.Name == model.Name);
            var loggedUserId = User.GetLoggedInUserId<string>();
            var loggedUser = await _userManager.FindByIdAsync(loggedUserId);
            
            if (exists)
            {
                return BadRequest(new BadRequestError("Role Name already exists."));
            }

            var newRole = new ApplicationRole();
            newRole.Id = Guid.NewGuid().ToString();
            newRole.Name = model.Name;
            newRole.NormalizedName = model.Name.ToLower();
            newRole.ConcurrencyStamp = Guid.NewGuid().ToString();
            //newRole.SiteId = loggedUser.CompanyId;
            var roleCreated = await _roleManager.CreateAsync(newRole);

            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRole(string id, RoleModel model)
        {
            var exists = _db.Roles.Any(x => x.Name == model.Name && x.Id != id);
            if (exists)
            {
                return BadRequest(new BadRequestError("Role Name already exists."));
            }

            var entity = await _roleManager.FindByIdAsync(id);
            if (entity == null)
            {
                return BadRequest(new BadRequestError("No role found with the specified id."));
            }

            entity = _mapper.Map(model, entity);

            entity.Name = model.Name;
            await _roleManager.UpdateAsync(entity);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRole(string id)
        {
            var entity = await _roleManager.FindByIdAsync(id);
            if (entity == null)
            {
                return BadRequest(new BadRequestError("No role found with the specified id."));
            }
            await _roleManager.DeleteAsync(entity);
            return NoContent();
        }


        #endregion
    }
}