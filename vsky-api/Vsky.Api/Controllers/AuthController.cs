using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Vsky.Api.ApiErrors;
using Vsky.Api.Models;
using Vsky.Core.Configuration;
using Vsky.Models;
using Vsky.Services.Messages;
using Vsky.Services.Users;
using Vsky.Api.Extensions;
using Microsoft.EntityFrameworkCore;
using Vsky.Data;


namespace Vsky.Api.Controllers
{
    [Route("auth")]
    public class AuthController : BaseController
    {
        #region Fields
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly JwtTokenConfig _jwtTokenConfig;
        private readonly IWorkflowMessageService _workflowMessageService;
        private readonly IUserService _userService;
        private readonly ApplicationDbContext _db;

        #endregion

        #region Ctor
        public AuthController(SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager,
            JwtTokenConfig jwtTokenConfig, IWorkflowMessageService workflowMessageService, IUserService userService, ApplicationDbContext db)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _jwtTokenConfig = jwtTokenConfig;
            _workflowMessageService = workflowMessageService;
            _userService = userService;
            _db = db;
        }
        #endregion

        #region Utilities
        private static long ToUnixEpochDate(DateTime date)
        {
            return (long)Math.Round((date.ToUniversalTime() - new DateTimeOffset(1970, 1, 1, 0, 0, 0, TimeSpan.Zero)).TotalSeconds);
        }

        private static string GenerakeToken(ApplicationUser user, JwtTokenConfig jwtTokenConfig, IList<string> roles)
        {
            // default claims
            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.Id),
                new(JwtRegisteredClaimNames.UniqueName, user.UserName),
                new(JwtRegisteredClaimNames.Jti, jwtTokenConfig.JtiGenerator().Result),
                new(JwtRegisteredClaimNames.Iat, ToUnixEpochDate(jwtTokenConfig.IssuedAt).ToString(), ClaimValueTypes.Integer64),
                new(JwtRegisteredClaimNames.Email, user.Email),
                new(JwtRegisteredClaimNames.Iss, jwtTokenConfig.Issuer),
            };

            // user roles as claims
            claims.AddRange(roles.Select(x => new Claim(ClaimTypes.Role, x)));

            // pass company id as a claim
            //if (!string.IsNullOrWhiteSpace(user.CompanyId))
            //{
            //    claims.Add(new("company_id", user.CompanyId));
            //}

            // the jwt security token and encode it
            var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtTokenConfig.SecurityKey));
            var signinCredentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);

            var jwt = new JwtSecurityToken(
                issuer: jwtTokenConfig.Issuer,
                audience: jwtTokenConfig.Audience,
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: jwtTokenConfig.Expiration,
                signingCredentials: signinCredentials);

            var encodedJwt = new JwtSecurityTokenHandler().WriteToken(jwt);

            return encodedJwt;
        }

        #endregion

        #region Login
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(TokenModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(new BadRequestError("Invalid login attempt."));

                // 1️⃣ Get user
                var user = await _userManager.FindByNameAsync(model.Username);

                if (user == null || user.Deleted || !user.Active)
                    return BadRequest(new BadRequestError("Invalid login attempt."));

                // 2️⃣ Check password
                var result = await _signInManager.PasswordSignInAsync(
                    user,
                    model.Password,
                    isPersistent: false,
                    lockoutOnFailure: true
                );

                if (!result.Succeeded)
                {
                    if (result.RequiresTwoFactor)
                    {
                        await _signInManager.SignOutAsync();
                        var code = await _userManager.GenerateTwoFactorTokenAsync(user, "Email");
                        await _workflowMessageService.SendTwoFactorToken(user, code);

                        return Ok(new AuthError(
                            (int)AuthErrorCodes.RequiresTwoFactor,
                            user.Email
                        ));
                    }

                    if (result.IsLockedOut)
                    {
                        return Ok(new AuthError(
                            (int)AuthErrorCodes.Lockedout,
                            "User account locked out."
                        ));
                    }

                    return BadRequest(new BadRequestError("Invalid login attempt."));
                }

                // 3️⃣ Get roles FIRST
                var roles = await _userManager.GetRolesAsync(user);

                // 4️⃣ Apply status check ONLY for Volunteers
                if (roles.Any(r => r.Equals("Volunteer", StringComparison.OrdinalIgnoreCase)))
                {
                    var volunteer = await _db.Volunteers
                        .AsNoTracking()
                        .FirstOrDefaultAsync(v => v.UserId == user.Id && !v.Deleted);

                    if (volunteer == null)
                    {
                        await _signInManager.SignOutAsync();
                        return Unauthorized(new { message = "Volunteer record not found." });
                    }

                    if (!string.Equals(volunteer.Status, "Approved", StringComparison.OrdinalIgnoreCase))
                    {
                        await _signInManager.SignOutAsync();

                        return Unauthorized(new
                        {
                            message = volunteer.Status switch
                            {
                                var s when s.Equals("Not Approved", StringComparison.OrdinalIgnoreCase)
                                    => "Your account is pending admin approval.",

                                var s when s.Equals("On Hold", StringComparison.OrdinalIgnoreCase)
                                    => "Your account is currently on hold.",

                                var s when s.Equals("Terminated", StringComparison.OrdinalIgnoreCase)
                                    => "Your account has been terminated.",

                                _ => "Your account is not allowed to login."
                            }
                        });
                    }
                }

                // 5️⃣ Generate JWT
                var token = GenerakeToken(user, _jwtTokenConfig, roles);

                return Ok(new TokenResultModel
                {
                    Token = token,
                    ExpiresIn = (int)_jwtTokenConfig.ValidFor.TotalSeconds,
                    CreatedAt = DateTime.UtcNow,
                    Username = user.UserName,
                    Email = user.Email,
                    Roles = roles.Select(r => r.ToLower()).ToArray()
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion


        #region Forgot Password
        [HttpPost("forgot-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(model.Email);

                if (user == null || user.Deleted || !(await _userManager.IsEmailConfirmedAsync(user)))
                {
                    return BadRequest(new BadRequestError("No user was found with the specified id."));
                }

                var password = _userService.GeneratePassword();

                var code = await _userManager.GeneratePasswordResetTokenAsync(user);

                var result = await _userManager.ResetPasswordAsync(user, code, password);

                if (result.Succeeded)
                {
                    await _workflowMessageService.SendResetPasswordEmail(user, password);

                    return Ok("Your password has been reset, and a new password has been sent to your email.");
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
                return BadRequest(new BadRequestError("No user was found with the specified id."));

            if (model.NewPassword != model.ConfirmPassword)
                return BadRequest(new BadRequestError("New password should match confirm password."));

            // ChangePasswordAsync changes the user password
            var result = await _userManager.ChangePasswordAsync(loggedUser, model.OldPassword, model.NewPassword);

            if (result.Succeeded)
            {
                //await _workflowMessageService.SendResetPasswordEmail(loggedUser, model.NewPassword);
                return Ok();
            }
            else
            {
                return InternalServerError(result.Errors);
            }
        }
        #endregion
    }
}