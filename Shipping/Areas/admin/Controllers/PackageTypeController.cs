using BL.Contracts;
using BL.Dtos;
using DAL.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UI.Helpers;

namespace UI.Areas.admin.Controllers
{
    [Area("admin")]
    [Authorize(Roles = "Admin")]
    public class PackageTypeController : Controller
    {
        private readonly IPackageType _packageType;
        public PackageTypeController(IPackageType packageType)
        {
            _packageType = packageType;
        }

        [HttpGet]
        public IActionResult Index()
        {
           var packageTypes = _packageType.GetAll();
            return View(packageTypes);
        }

        [HttpGet]
        public IActionResult Edit(Guid Id)
        {
            // Add New
            if (Id == Guid.Empty)
            {
                return View(new PackageTypeDto());
            }

            // Edit Existing
            var packageType = _packageType.GetById(Id);

            if (packageType == null)
                return NotFound();

            return View(packageType);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(PackageTypeDto data)
        {
            if (!ModelState.IsValid)
            {
                return View("Edit", data);
            }

            try
            {
                if (data.Id == Guid.Empty)
                {
                    _packageType.Add(data);
                }
                else
                {
                    _packageType.Update(data, data.Id);
                }
                TempData["MessageType"] = MessageType.SaveSuccess;
            }
            catch (Exception ex)
            {
                TempData["MessageType"] = MessageType.SaveFailed;
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(Guid id)
        {
            TempData["MessageType"] = null;

            try
            {
                _packageType.ChangeStatus(id, 0);
                TempData["MessageType"] = (int)MessageType.DeleteSuccess;
            }
            catch (Exception)
            {
                TempData["MessageType"] = (int)MessageType.DeleteFailed;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
