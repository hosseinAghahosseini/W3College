using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealProject.Entities;
using RealProject.Models;
using RealProject.Services;
using System.Data;
using System.Diagnostics;
using System.Security.Claims;

namespace RealProject.Controllers
{
    public class CrudController<S,E> : BaseController
        where S : BaseService<E>
        where E : Base
    {
        protected readonly S _service;

        public CrudController(AppDbContext context, IServiceProvider provider) : base(context)
        {
            _service = provider.GetRequiredService<S>();
        }

        public IActionResult Index(bool orderByDesc = true, int PageNum = 1, int PageSize = 10)
        {
            var res = _service.ReadPagination(orderByDesc, PageNum, PageSize);

            ViewBag.PageCount = Math.Ceiling((double)_service.GetCount() / (double)PageSize);

            return View(res);
        }

        public IActionResult Details(int Id)
        {
            var res = _service.ReadSingle(Id);
            if (res == null)
                return RedirectToAction("Index", new { Message = "error" });

            return View(res);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(E Model)
        {
            Model.CreationDate = DateTime.Now;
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

        public IActionResult Edit(int Id)
        {
            var res = _service.ReadSingle(Id);
            if (res == null)
                return RedirectToAction("Index", new { Message = "error" });

            return View(res);
        }

        [HttpPost]
        public IActionResult Edit(E Model)
        {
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

        public IActionResult Delete(int Id)
        {
            var res = _service.DeleteById(Id);
            if (res > 0)
                return RedirectToAction("Index", new { Message = "success" });
            else
                return RedirectToAction("Index", new { Message = "error" });
        }

    }
}
