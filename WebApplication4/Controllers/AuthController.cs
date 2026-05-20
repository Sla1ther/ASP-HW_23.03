using Microsoft.AspNetCore.Mvc;
using WebApplication4.DTOs;
using WebApplication4.Models;
using WebApplication4.Services.Interfaces;

namespace WebApplication4.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(RegisterDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            try
            {
                _authService.Register(dto);
                return RedirectToAction("Users", "Auth");
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(dto);
            }
        }

        [HttpGet]
        public IActionResult Users()
        {
            try
            {
                var users = _authService.GetUsers();
                return View(users ?? new List<User>());
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Error retrieving users: " + ex.Message);
                return View(new List<User>());
            }
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}