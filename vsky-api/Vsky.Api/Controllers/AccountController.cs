using System;
using System.IO;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Vsky.Api.ApiErrors;
using Vsky.Api.Extensions;
using Vsky.Api.Models;
using Vsky.Data;
using Vsky.Models;
using Vsky.Services.Users;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace Vsky.Api.Controllers
{
    [Route("account")]
    public class AccountController : BaseController
    {
        #region Fields

        private readonly IMapper _mapper;
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly IUserService _userService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _config;

        #endregion

        #region Ctor

        public AccountController(
            IMapper mapper,
            ApplicationDbContext db,
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            IUserService userService,
            IWebHostEnvironment env,
            IConfiguration config
        )
        {
            _mapper = mapper;
            _db = db;
            _userManager = userManager;
            _roleManager = roleManager;
            _userService = userService;
            _env = env;
            _config = config;
        }


        #endregion

        #region Methods

        [HttpGet("profile")]
        public async Task<IActionResult> GetUserProfile()
        {
            var loggedUserId = User.GetLoggedInUserId<string>();
            var loggedUser = await _userManager.FindByIdAsync(loggedUserId);

            if (loggedUser == null || loggedUser.Deleted)
            {
                return BadRequest(new BadRequestError("No user was found with the specified id."));
            }

            // Map to UserModel (or your response model)
            var model = _mapper.Map<UserModel>(loggedUser);

            // Explicitly include the ProfilePhotoUrl
            model.ProfilePhotoUrl = loggedUser.ProfilePhotoUrl;

            return Ok(model);
        }


        [HttpPost("profile")]
        public async Task<IActionResult> UpdateUser([FromForm] UserModel model)
        {
            if (ModelState.IsValid)
            {
                var loggedUserId = User.GetLoggedInUserId<string>();
                var loggedUser = await _userManager.FindByIdAsync(loggedUserId);

                if (loggedUser == null || loggedUser.Deleted)
                {
                    return BadRequest(new BadRequestError("No user was found with the specified id."));
                }

                var user = _mapper.Map(model, loggedUser);
                user.UpdatedById = User.GetLoggedInUserId<string>();
                user.UpdatedOnUtc = DateTime.UtcNow;


                var result = await _userManager.UpdateAsync(user);
                if (result.Succeeded)
                {
                    return Ok(user);
                }
                else
                {
                    return InternalServerError(result.Errors);
                }
            }

            return ModelStateError(ModelState);
        }

        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword(ChangePasswordModel model)
        {
            var loggedUserId = User.GetLoggedInUserId<string>();
            var loggedUser = await _userManager.FindByIdAsync(loggedUserId);

            if (loggedUser == null || loggedUser.Deleted)
            {
                return BadRequest(new BadRequestError("No user was found with the specified id."));
            }

            if (model.NewPassword != model.ConfirmPassword)
            {
                return BadRequest(new BadRequestError("New password should match confirm password."));
            }

            // ChangePasswordAsync changes the user password
            var result = await _userManager.ChangePasswordAsync(loggedUser, model.OldPassword, model.NewPassword);

            if (result.Succeeded)
            {
                return Ok();
            }
            else
            {
                return InternalServerError(result.Errors);
            }
        }

        [HttpPost("create")]
        [Authorize(Roles = "Administrator,SuperAdmin")]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserModel model)
        {
            if (!ModelState.IsValid)
                return ModelStateError(ModelState);

            var existingUser = await _userManager.FindByEmailAsync(model.Email);
            if (existingUser != null)
                return BadRequest(new BadRequestError("A user with this email already exists."));

            var user = new ApplicationUser
            {
                UserName = model.UserName,
                Email = model.Email,
                EmailConfirmed = true,
                CreatedOnUtc = DateTime.UtcNow,
                Active = true
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
                return InternalServerError(result.Errors);

            if (!string.IsNullOrEmpty(model.Role))
            {
                var roleExists = await _roleManager.RoleExistsAsync(model.Role);
                if (!roleExists)
                    return BadRequest(new BadRequestError($"Role '{model.Role}' does not exist."));
                await _userManager.AddToRoleAsync(user, model.Role);
            }

            var response = _mapper.Map<UserModel>(user);
            return Ok(response);
        }

        [HttpPost("update-contact")]
        public async Task<IActionResult> UpdateLoggedInUserContact([FromBody] UpdateUserContactModel model)
        {
            if (!ModelState.IsValid)
                return ModelStateError(ModelState);

            var loggedUserId = User.GetLoggedInUserId<string>();
            var user = await _userManager.FindByIdAsync(loggedUserId);

            if (user == null || user.Deleted)
                return BadRequest(new BadRequestError("No logged-in user found."));

            if (!string.Equals(user.UserName, model.UserName, StringComparison.OrdinalIgnoreCase))
            {
                // Check if new username already exists
                var existingUser = await _userManager.FindByNameAsync(model.UserName);
                if (existingUser != null)
                    return BadRequest(new BadRequestError("Username is already exist."));

                user.UserName = model.UserName;
                user.NormalizedUserName = model.UserName.ToUpperInvariant();
            }

            user.Email = model.Email;
            user.PhoneNumber = model.PhoneNumber;
            user.UpdatedOnUtc = DateTime.UtcNow;
            user.UpdatedById = loggedUserId;

            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
                return Ok(new { message = "Profile updated successfully.", user.UserName, user.Email, user.PhoneNumber });
            else
                return InternalServerError(result.Errors);
        }

        [HttpPost("upload-profile-photo")]
        public async Task<IActionResult> UploadProfilePhoto([FromForm] IFormFile photo, [FromForm] string userId)
        {
            if (photo == null || photo.Length == 0)
                return BadRequest("No file uploaded");

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return BadRequest("User not found");

            var uploadsFolder = Path.Combine(_env.WebRootPath, "upload", "profile");

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(photo.FileName)}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await photo.CopyToAsync(stream);
            }

            var fileUrl = $"{Request.Scheme}://{Request.Host}/upload/profile/{fileName}";

            user.ProfilePhotoUrl = fileUrl;
            await _userManager.UpdateAsync(user);

            return Ok(new
            {
                message = "Profile photo uploaded successfully",
                photoUrl = fileUrl
            });
        }




        #endregion
    }
}
