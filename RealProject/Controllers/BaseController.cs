using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealProject.Entities;
using RealProject.Models;
using RealProject.Services;
using RealProject.Utility;
using System.Data;
using System.Diagnostics;
using System.Security.Claims;

namespace RealProject.Controllers
{
    public class BaseController : Controller
    {
        protected readonly AppDbContext _context;
        public BaseController(AppDbContext context)
        {
            _context = context;
        }

        protected int GetLoggedInUserId()
        {
            try
            {
                ClaimsPrincipal cp = this.User;
                return Int32.Parse(cp.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);
            }
            catch { }
            return -1;
        }

        protected async Task<string?> UploadFile(IFormFile UploadedFile, string DirectoryName)
        {
            try
            {
                string addr = "wwwroot/upload/" + DirectoryName;
                string nameOfFile = Security.RandomString() + "_" + UploadedFile.FileName;
                var path = Path.Combine(Directory.GetCurrentDirectory(), addr, nameOfFile);
                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await UploadedFile.CopyToAsync(stream);
                }
                addr = "/upload/" + DirectoryName + "/";
                return addr + nameOfFile;
            }
            catch { }
            return null;
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
