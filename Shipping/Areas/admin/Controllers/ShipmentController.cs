using BL.Contract;
using BL.Contracts.Shipment;
using BL.Services.Shipment.ManageState;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace UI.Areas.admin.Controllers
{
    [Area("admin")]
    [Authorize]
    public class ShipmentController : Controller
    {
        private readonly IShipmentQuery _shipmentService;
        private readonly ILogger<ShipmentController> _logger;
        public ShipmentController(IShipmentQuery shipmentService, ILogger<ShipmentController> logger)
        {
            _shipmentService = shipmentService;
            _logger = logger;
        }
        public async Task<IActionResult> IndexAsync(int page = 1)
        {
            ShipmentStatusEnum? status = ShipmentStatusEnum.Created;
            if (User.IsInRole("Admin"))
                status = null;
            else if (User.IsInRole("Reviewer"))
                status = ShipmentStatusEnum.Created;
            else if (User.IsInRole("Operation"))
                status = ShipmentStatusEnum.Approved;
            else if (User.IsInRole("Operation Manager"))
                status = ShipmentStatusEnum.ReadyForShip;

            var shipments = await _shipmentService.GetShipments(page, 10, false, status);
            return View(shipments);
        }
        public IActionResult Edit(Guid? id)
        {
            return View();
        }
    }
}
