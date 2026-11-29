using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealProject.Controllers;
using RealProject.Entities;
using RealProject.Models;
using RealProject.Services;
using System.Data;
using System.Diagnostics;
using System.Security.Claims;

namespace RealProject.Areas.Instructor.Controllers
{
    [Area("Instructor")]
    public class HomeController : BaseController
    {
        public HomeController(AppDbContext context) : base(context) { }

        public IActionResult Index()
        {
            return View();
        }
    }
}
