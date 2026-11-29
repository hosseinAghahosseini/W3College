using Microsoft.AspNetCore.Mvc;
using RealProject.Controllers;
using RealProject.Entities;
using RealProject.Models;
using RealProject.Services;
using System.Diagnostics;

namespace RealProject.Areas.Instructor.Controllers
{
    [Area("Instructor")]
    public class VideoController : BaseController
    {
        public VideoController(AppDbContext context) : base(context) { }

        public IActionResult Create()
        {
            var qualities = Video.GetQualityList();
            ViewBag.QualityList = qualities;
            return View();
        }
    }
}
