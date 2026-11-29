using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealProject.Controllers;
using RealProject.Entities;
using RealProject.Models;
using RealProject.Services;
using System.Data;
using System.Diagnostics;
using System.Security.Claims;

namespace RealProject.Areas.User.Controllers
{
    [Area("User")]
    public class HomeController : BaseController
    {
        public HomeController(AppDbContext context) : base(context) { }

        [Authorize(Roles = "User")]
        public IActionResult Account()
        {
            return View();
        }

        public IActionResult Index()
        {
            CourseService courseService = new CourseService(_context);
            var res = courseService.ReadAll();
            return View(res);
        }
    }
}
