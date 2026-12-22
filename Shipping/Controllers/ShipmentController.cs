
using BL.Contract;
using BL.Contract.Shipment;
using BL.Contracts.Shipment;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ui.Controllers
{
    [Authorize]
    public class ShipmentController : Controller
    {
        private readonly ILogger<ShipmentController> _logger;
        private readonly IShipmentQuery _shipment;
        public ShipmentController(ILogger<ShipmentController> logger, IShipmentQuery shipment)
        {
            _logger = logger;
            _shipment = shipment;
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Create()
        {
            return View();
        }


        public async Task<IActionResult> List(int page = 1)
        {
            var shipments = await _shipment.GetShipments(page, 10, true, null);
            return View(shipments);
        }

        public IActionResult Show(Guid id)
        {
            return View();
        }

        public IActionResult Edit(Guid id)
        {
            return View();
        }

        public IActionResult Delete(Guid id)
        {
            _shipment.ChangeStatus(id,0);
            return RedirectToAction("List");
        }
    }
} 
