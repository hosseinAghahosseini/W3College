using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealProject.Entities;
using RealProject.Models;
using RealProject.Services;
using System.Diagnostics;
using System.Security.Claims;

namespace RealProject.Areas.User.Controllers
{
    public class UserController : Controller
    {
        private readonly AppDbContext _context;
        public UserController(AppDbContext context)
        {
            _context = context;
        }

        [Authorize(Roles = "User")]
        public IActionResult Index()
        {
            UserService service = new UserService(_context);
            var user = service.ReadSingle(1);
            ViewBag.Name = user.FirstName + " " + user.LastName;
            return View();
        }

        public IActionResult Forbidden()
        {
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(UserRegisterModel Model)
        {
            UserService userService = new UserService(_context);

            if (Model.Password != Model.RePassword) 
            {
                ViewBag.Message = "Password Mismatch";
                return View();
            }

            Model.Password = Utility.Security.QuickHash(Model.Password);

            RealProject.Entities.User user = new Entities.User
            {
                FirstName = Model.FirstName,
                LastName = Model.LastName,
                CreationDate = DateTime.Now,
                PhoneNumber = Model.PhoneNumber,
                Password = Model.Password
            };

            var res = userService.Create(user);
            if (res >= 0)
            {
                return RedirectToAction("Login", new { Msg = "Register Successful" });
            }
            ViewBag.Message = "Register failed";

            return View();
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(UserLoginModel Model)
        {
            UserService userService = new UserService(_context);
            var res = userService.Login(Model);

            if (res < 0)
            {
                ViewBag.Message = "Login Failed";
                return View();
            }

            var claims = new List<Claim> {
                new Claim(ClaimTypes.NameIdentifier, res.ToString()),
                new Claim(ClaimTypes.Role, "User")
            };

            var claimsIdentity = new ClaimsIdentity(
                claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties { };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            return RedirectToAction("Index");
        }

        [Authorize(Roles = "User")]
        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
              CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", new { Message = "Logout Successful" });
        }

    }
}
