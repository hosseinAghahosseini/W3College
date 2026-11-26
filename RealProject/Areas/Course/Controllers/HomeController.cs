using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealProject.Entities;
using RealProject.Models;
using RealProject.Services;
using System.Data;
using System.Diagnostics;
using System.Security.Claims;

namespace RealProject.Areas.User.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            CourseService courseService = new CourseService(_context);

            var fullCourse = courseService.GetAllVideosOfACousre(3);

            var res = courseService.ReadAll();
            return View(res);
        }

        [Authorize(Roles = "User")]
        public IActionResult Create()
        {
            InstructorService service = new InstructorService(_context);
            var instructors = service.ReadAll();

            ViewBag.Instructors = instructors;
            ViewData["Instructors"] = instructors;

            return View();
        }

        [Authorize(Roles = "User")]
        [HttpPost]
        public async Task<IActionResult> Create(Course Model, IFormFile UploadedFile)
        {
            CourseService courseService = new CourseService(_context);

            //image upload
            if (UploadedFile != null)
            {
                string addr = "wwwroot/upload/courses";
                string nameOfFile = UploadedFile.FileName;
                var path = Path.Combine(Directory.GetCurrentDirectory(), addr, nameOfFile);
                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await UploadedFile.CopyToAsync(stream);
                }
                addr = "/upload/users/";
                Model.ThumbnailUrl = addr + nameOfFile;
            }

            var res = courseService.Create(Model);
            if(res > 0)
            {
                return RedirectToAction("Index", new { Message = "success" });
            }
            else
            {
                return RedirectToAction("Index", new { Message = "error" });
            }
        }

        [Authorize(Roles = "User")]
        public IActionResult Edit(int Id)
        {
            CourseService courseService = new CourseService(_context);
            var course = courseService.ReadSingle(Id);
            if (course == null)
                return RedirectToAction("Index", new {Message = "error"});

            return View(course);
        }

        [Authorize(Roles = "User")]
        [HttpPost]
        public IActionResult Edit(Course Model)
        {
            ClaimsPrincipal cp = this.User;
            string userId = cp.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value;

            CourseService courseService = new CourseService(_context);

            //Check if user has access to course
            //bool hasAccess = courseService.HasAccess(Int32.Parse(userId), Model.Id);
            //if (!hasAccess)
            //{
            //    return Redirect("/Auth/User/Forbidden/");
            //}

            var res = courseService.Update(Model);
            if (res > 0)
            {
                return RedirectToAction("Index", new { Message = "success" });
            }
            else
            {
                return RedirectToAction("Index", new { Message = "error" });
            }
        }

        public IActionResult Delete(int Id)
        {
            CourseService courseService = new CourseService(_context);
            var res = courseService.DeleteById(Id);
            if (res > 0)
                return RedirectToAction("Index", new { Message = "success" });
            else
                return RedirectToAction("Index", new { Message = "error" });
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
