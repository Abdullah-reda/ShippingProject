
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
        private readonly IShippment _IShipment;
        public ShipmentController(ILogger<ShipmentController> logger, IShippment iGenericRepository)
        {
            _logger = logger;
            _IShipment = iGenericRepository;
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
            var shipments = await _IShipment.GetShipments(page, 10);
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
            _IShipment.ChangeStatus(id,0);
            return RedirectToAction("List");
        }
    }
} 
