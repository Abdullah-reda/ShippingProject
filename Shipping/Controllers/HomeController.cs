using BL.Contracts.Shipment;
using BL.Dtos;
using DAL.Contracts;
using Domains;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shipping.Models;
using System.Diagnostics;

namespace Shipping.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }
        //void TestShipment()
        //{
        //    var testShipment = new ShippmentDto
        //    {
        //        Id = Guid.NewGuid(),
        //        ShippingDate = DateTime.UtcNow,
        //        PickupDate = DateTime.UtcNow.AddDays(3),

        //        SenderId = Guid.Empty,
        //        UserSender = new UserSebderDto
        //        {
        //            Id = Guid.NewGuid(),
        //            UserId = Guid.NewGuid(),
        //            SenderName = "Ali Sender",
        //            Email = "sender@example.com",
        //            Phone = "01012345678",
        //            PostalCode = "12345",
        //            ContactName = "Ali Sender Contact",
        //            AddressLine2 = "Apartment 5B, Sender Tower",
        //            IsDefaultAddress = true,
        //            CityId = Guid.Parse("d346906f-c756-4b72-9151-f86ca5ba4050"),
        //            Address = "123 Sender Street"
        //        },

        //        ReceiverId = Guid.Empty,
        //        UserReceiver = new UserReceiverDto
        //        {
        //            Id = Guid.NewGuid(),
        //            UserId = Guid.NewGuid(),
        //            ReceiverName = "Omar Receiver",
        //            Email = "receiver@example.com",
        //            Phone = "01087654321",
        //            PostalCode = "54321",
        //            ContactName = "Omar Receiver Contact",
        //            AddressLine2 = "Floor 2, Receiver Building",
        //            IsDefaultAddress = true,
        //            CityId = Guid.Parse("d346906f-c756-4b72-9151-f86ca5ba4050"),
        //            Address = "456 Receiver Road"
        //        },

        //        ShippingTypeId = Guid.Parse("6085a6b1-e4d4-4190-9a4e-0046aa68f6e5"),
        //        PackageTypeId = null, // optional
        //        Width = 25.0,
        //        Height = 15.0,
        //        Weight = 5.5,
        //        Length = 30.0,
        //        PackageValue = 1000m,
        //        ShippingRate = 75.0m,
        //        PaymentMethodId = null,
        //        UserSubscriptionId = null,
        //        TrackingNumber = 10000001,
        //        ReferenceId = Guid.NewGuid()
        //    };
        //    _shipping.Create(testShipment);
        //}
        public IActionResult Index()
        {
           // TestShipment();
            return View();
        }
        public IActionResult Payment()
        {
            return View();
        }


        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
