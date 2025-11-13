
using Microsoft.AspNetCore.Mvc;
using ExpenseTracker.Application.Common.Interfaces.IService;
using Microsoft.AspNetCore.Identity.Data;

namespace ExpenseTracker.Presentation.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ITokenService _tokenService;
        private readonly IUserService _userService;

        public AuthController(ITokenService tokenService, IUserService userService)
        {
            _tokenService = tokenService;
            _userService = userService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            // validate credentials
            var user = _userService.ValidateUserCredentials(request.Email, request.Password);
            if (user == null)
            {
                return Unauthorized(new { message = "Invalid username and password" });
            }

            // generate token
            var token = _tokenService.GenerateToken(user);

            return Ok(new { token });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] LoginRequest request)
        {
            // validate username
            var user = _userService.ValidateUsername(request.Email);

            if (user == null)
            {
                // register a new user
                var succcess = await _userService.RegisterNewUserAsync(request.Email, request.Password);
                if (!succcess)
                {
                    return BadRequest("Unable to register new user");
                }
                return Ok("User registered successfully");
            }

            return Ok("User already exist");
        }
    }
}