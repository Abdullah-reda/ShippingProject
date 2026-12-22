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
    public class CarriersController : Controller
    {
        private readonly ICarrier _carrier;
        public CarriersController(ICarrier carrier)
        {
            _carrier = carrier;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
           var carrier = await _carrier.GetAll();
            return View(carrier);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid Id)
        {
            // Add New
            if (Id == Guid.Empty)
            {
                return View(new CarrierDto());
            }

            // Edit Existing
            var carrier = await _carrier.GetById(Id);

            if (carrier == null)
                return NotFound();

            return View(carrier);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(CarrierDto data)
        {
            if (!ModelState.IsValid)
            {
                return View("Edit", data);
            }

            try
            {
                if (data.Id == Guid.Empty)
                {
                   await _carrier.Add(data);
                }
                else
                {
                   await _carrier.Update(data, data.Id);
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
        public async Task<IActionResult> Delete(Guid id)
        {
            TempData["MessageType"] = null;

            try
            {
                await _carrier.ChangeStatus(id, 0);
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
