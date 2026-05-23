using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WebApplication4.DTOs;
using WebApplication4.Models;
using WebApplication4.Services.Interfaces;


namespace WebApplication4.Controllers
{
    [ApiController]
    [Route("auth")]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IAuthService _authService;

        public AuthController(IConfiguration configuration, IAuthService authService)
        {
            _configuration = configuration;
            _authService = authService;
        }

        [HttpGet("register")]
        public IActionResult RegisterGet()
        {
            return Ok();
        }

        [HttpPost("register")]
        public IActionResult Register(RegisterDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                _authService.Register(dto);
                return Ok();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            if (request.login != "qwe@gmail.com" && request.password != "qweqwe")
            {
                return Unauthorized("Wrong login or password");
            }
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, request.login),
                new Claim(ClaimTypes.Role, "Admin")
            };
            var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:key"]));

            var datajwt = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:issuer"],
                audience: _configuration["Jwt:audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: datajwt
                );

            var finaltoken = new JwtSecurityTokenHandler().WriteToken(token);
            return Ok(new
            {
                token = finaltoken
            });

        }
        [HttpGet("users")]
        public IActionResult Users()
        {
            try
            {
                var users = _authService.GetUsers();
                return Ok(users ?? new List<User>());
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Error retrieving users: " + ex.Message });
            }
        }

        [Authorize]
        [HttpGet("profile")]
        public IActionResult Index()
        {
            return Ok(new
            {
                msg = "you have access",
                user = User.Identity.Name
            });
        }
    }
}