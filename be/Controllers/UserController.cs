using AD_D_Summit_BackEnd.Models;
using AD_D_Summit_BackEnd.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AD_D_Summit_BackEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _service;
        private readonly IConfiguration _config;
        private readonly ITokenBlacklistService _tokenBlacklistService;

        public UserController(IUserService service, IConfiguration config, ITokenBlacklistService tokenBlacklistService)
        {
            _service = service;
            _config = config;
            _tokenBlacklistService = tokenBlacklistService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegistrationRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _service.RegisterUserAsync(request);

            if (result.Success)
            {
                return Ok(new { result.Message, request.Email, StatusCode = 200 });
            }
            else
            {
                return BadRequest(new { result.Message, StatusCode = 400 });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var isValid = await _service.UserLogin(request);
            if (!isValid.Success)
                return Unauthorized(new { message = "Invalid credentials" });

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, request.Email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.Email, request.Email)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddDays(1),
                signingCredentials: creds
            );

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token),
                email = request.Email
            });
        }

        [Authorize]
        [HttpPost("logout")]
        public IActionResult Logout()
        {
            var token = HttpContext.Request.Headers.Authorization.ToString().Replace("Bearer ", "");

            if (!string.IsNullOrEmpty(token))
            {
                var handler = new JwtSecurityTokenHandler();
                var jwtToken = handler.ReadJwtToken(token);
                var expiry = jwtToken.ValidTo;

                _tokenBlacklistService.BlacklistToken(token, expiry);
            }

            return Ok(new { message = "Logged out successfully", statusCode = 200});
        }
#if !V1_RELEASE
        /* Removing this functionality as it will not be required for V1 release
        *
        * These endpoints are currently disabled and will not be exposed in the initial version.
        * Future releases may include authentication features based on evolving requirements.
        */
        [Authorize]
        [HttpGet("getuserprofile")]
        public async Task<IActionResult> GetUserProfile()
        {
            var email = User.FindFirst(ClaimTypes.Email)?.Value;

            if (email == null)
                return Unauthorized(new { message = "Invalid token: email claim missing" });

            var request = new UserProfileRequest { Email = email };
            var result = await _service.UserProfile(request);

            if (!result.Success)
            {
                return NotFound(new
                {
                    message = result.Message,
                    statusCode = 404
                });
            }

            if (result.Profile == null)
            {
                return NotFound(new
                {
                    message = "Profile data is empty.",
                    statusCode = 404
                });
            }

            return Ok(new
            {
                message = result.Message,
                statusCode = 200,
                profile = result.Profile
            });
        }

        [Authorize]
        [HttpPost("updateprofile")]
        public async Task<IActionResult> UpdateProfile([FromForm] UpdateProfileRequest request, IFormFile? profilePicture)
        {
            //IFormFile nullable alows user to update profile without updating PP
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (profilePicture != null && profilePicture.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(profilePicture.FileName);
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await profilePicture.CopyToAsync(stream);
                }
                request.ImageUrl = $"/uploads/{uniqueFileName}";
            }

            var result = await _service.UpdateUserProfileAsync(request);

            if (result.Success)
            {
                return Ok(new
                {
                    message = result.Message,
                    statusCode = 200
                });
            }
            else
            {
                return BadRequest(new
                {
                    message = result.Message,
                    statusCode = 400
                });
            }
        }
#endif

        //[Authorize]
        [HttpPost("ConfirmAttendance")]
        public async Task<IActionResult> ConfirmAttendance([FromBody] ConfirmAttendanceRequest request)
        {
            var result = await _service.ConfirmAttendanceAsync(request);

            if (result.Success)
            {
                return Ok(new
                {
                    message = result.Message,
                    statusCode = 200
                });
            }
            else
            {
                return BadRequest(new
                {
                    message = result.Message,
                    statusCode = 400
                });
            }
        }

        //[Authorize]
        [HttpPost("ConfirmTravel")]
        public async Task<IActionResult> ConfirmTravel([FromBody] ConfirmTravelRequest request)
        {
            var result = await _service.ConfirmTravelAsync(request);

            if (result.Success)
            {
                return Ok(new
                {
                    message = result.Message,
                    statusCode = 200
                });
            }
            else
            {
                return BadRequest(new
                {
                    message = result.Message,
                    statusCode = 400
                });
            }
        }

        [HttpGet("AttendeeCount")]
        [ProducesResponseType(typeof(AttendeeCountResponse), 200)]
        public async Task<IActionResult> GetConfirmedAttendeeCount()
        {
            var result = await _service.GetConfirmedAttendeeCountAsync();

            if (result.Success)
            {
                return Ok(new AttendeeCountResponse
                {
                    Message = result.Message,
                    Count = result.Count,
                    StatusCode = 200
                });
            }

            return BadRequest(new AttendeeCountResponse
            {
                Message = result.Message,
                Count = 0,
                StatusCode = 400
            });
        }

    }


}
