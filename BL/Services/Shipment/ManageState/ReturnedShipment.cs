using BL.Contract;
using BL.Contracts;
using BL.Contracts.Shipment;
using BL.Dtos;
using BL.Services.Shipment.ManageState;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Shipment
{
    public class ReturnedShipment : IShipmentStateHandler
    {
        IShipmentCommand _shippment;
        IShipmentStatus _status;
        IUserService _userService;
        public ReturnedShipment(IShipmentCommand shippment, IShipmentStatus status,
            IUserService userService)
        {
            _shippment = shippment;
            _status = status;
            _userService = userService;
        }

        public ShipmentStatusEnum TargetState { get => ShipmentStatusEnum.Returned; }

        public async Task HandleState(ShippmentDto shipment)
        {
            await _shippment.ChangeStatus(shipment.Id, (int)TargetState);
            await _status.Add(shipment.Id, TargetState);
        }
    }
}
