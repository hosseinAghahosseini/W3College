using RealProject.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealProject.Entities;
using RealProject.Models;
using RealProject.Services;
using System.Data;
using System.Diagnostics;
using System.Security.Claims;
using RealProject.Utility;

namespace RealProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class InstructorController : CrudController<InstructorService, Entities.Instructor>
    {
        public InstructorController(AppDbContext context, IServiceProvider provider) : base(context, provider) { }

        [HttpPost]
        public async Task<IActionResult> CreateWithFile(Entities.Instructor Model, IFormFile UploadedFile)
        {
            Model.CreationDate = DateTime.Now;
            Model.Password = Security.QuickHash(Model.Password);
            if(UploadedFile != null)
            {
                string? fileName = await UploadFile(UploadedFile, "instructors");
                if (fileName != null)
                    Model.ImageUrl = fileName;
            }
            var res = _service.Create(Model);
            if (res > 0)
            {
                return RedirectToAction("Index", new { Message = "success" });
            }
            else
            {
                return RedirectToAction("Index", new { Message = "error" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> EditWithFile(Entities.Instructor Model, string NewPassword, IFormFile UploadedFile)
        {
            if(!string.IsNullOrWhiteSpace(NewPassword))
            {
                Model.Password = Security.QuickHash(NewPassword);
            }
            if (UploadedFile != null)
            {
                string fileName = await UploadFile(UploadedFile, "Instructor");
                if (fileName != null)
                    Model.ImageUrl = fileName;
            }
            var res = _service.Update(Model);
            if (res > 0)
            {
                return RedirectToAction("Index", new { Message = "success" });
            }
            else
            {
                return RedirectToAction("Index", new { Message = "error" });
            }
        }
    }
}
