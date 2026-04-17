using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Personal_Budget_Tracker_Api.DTO;
using Personal_Budget_Tracker_Api.Cache;
using Personal_Budget_Tracker_Api.Services;
using System.Security.Claims;

namespace Personal_Budget_Tracker_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService authService;
        private readonly IValidator<RegisterDTO> registervalidator;
        private readonly IValidator<LoginDTO> loginvalidator;
        private readonly ICacheService cacheService;

        public AuthController(IAuthService authService,IValidator<RegisterDTO> Registervalidator, IValidator<LoginDTO> loginvalidator,ICacheService cacheService)
        {
            this.authService = authService;
            this.registervalidator = Registervalidator;
            this.loginvalidator = loginvalidator;
            this.cacheService = cacheService;
        }
        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegisterDTO user)
        {
            var result = await registervalidator.ValidateAsync(user);
            if (!result.IsValid)
            {
                return BadRequest("Email is already taken");

            }
            await authService.RegisterAsync(user);
            return Ok();
        }
        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginDTO user)
        {
            var result = await loginvalidator.ValidateAsync(user);

            if(result.IsValid)
            {
               var token = await authService.LoginAsync(user);
                if (token is null)
                {
                return BadRequest("Email or password is wrong");

                }
                return Ok(token);

            }
            return Unauthorized(result.ToDictionary());
           
        }
        [HttpPost("RefreshToken")]
        public async Task<IActionResult> RefreshToken(RefreshTokenRequestDto request)
        {
            var user = await authService.RefreshToken(request);
            if (user is null)
            {
                return BadRequest("Invalid Refresh Token or user.");
            }
            return Ok(user);
        }
        [HttpPost("Logout")]
        [Authorize]
        public async Task<IActionResult> LogOut()
        {
            var userclaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (userclaim == null)
            {
                return Unauthorized("User identifier not found in token.");
            }
            bool result = await authService.LogOut(Guid.Parse(userclaim.Value));
            if(result == true)
            {
                return Ok("Logged out successfully");
            }
            return BadRequest("Could not process logout.");

        }
    }
}