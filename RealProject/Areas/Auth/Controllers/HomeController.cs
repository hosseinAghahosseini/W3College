using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealProject.Controllers;
using RealProject.Entities;
using RealProject.Models;
using RealProject.Services;
using System.Diagnostics;
using System.Security.Claims;

namespace RealProject.Areas.Auth.Controllers
{
    [Area("Auth")]
    public class HomeController : BaseController
    {
        public HomeController(AppDbContext context) : base(context) { }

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
            if (Model == null)
            {
                ViewBag.Message = "Login Failed";
                return RedirectToAction("Login");
            }

            int res = -2;
            if(Model.Role == "User")
            {
                UserService service = new UserService(_context);
                res = service.Login(Model);
            }
            else if (Model.Role == "Instructor")
            {
                InstructorService service = new InstructorService(_context);
                res = service.Login(Model);
            }
            else if (Model.Role == "Admin")
            {
                AdminService service = new AdminService(_context);
                res = service.Login(Model);
            }

            if (res < 0)
            {
                ViewBag.Message = "Login Failed. No user was found.";
                return View();
            }

            var claims = new List<Claim> {
                new Claim(ClaimTypes.NameIdentifier, res.ToString()),
                new Claim(ClaimTypes.Role, Model.Role)
            };

            var claimsIdentity = new ClaimsIdentity(
                claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties { };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            return RedirectToAction("Index", "Home", new { area = Model.Role });
        }

        [Authorize(Roles = "User,Admin,Instructor")]
        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
              CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", new { Message = "Logout Successful" });
        }

        public IActionResult Forbidden()
        {
            return View();
        }
    }
}
