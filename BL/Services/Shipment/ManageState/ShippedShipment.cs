using AutoMapper;
using BL.Contract;
using BL.Contracts;
using BL.Contracts.Shipment;
using BL.Dtos;
using Domains;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Shipment.ManageState
{
    public class ShippedShipment : IShipmentStateHandler
    {
        IShipmentCommand _shipment;
        IShipmentStatus _status;
        IUserService _userService;
        public ShippedShipment(IShipmentCommand shippment, IShipmentStatus status,
            IUserService userService)
        {
            _shipment = shippment;
            _status = status;
            _userService = userService;
        }

        public ShipmentStatusEnum TargetState { get => ShipmentStatusEnum.Shipped; }

       public async Task HandleState(ShippmentDto shipment)
        {
            var userId = _userService.GetLoggedInUser();

            await _shipment.EditFields(shipment.Id, a =>
            {
                a.DelivryDate = shipment.DelivryDate;
                a.CurrentState = (int)TargetState;
                a.UpdatedBy = userId;
                a.UpdatedDate = DateTime.UtcNow;
            });
            await _shipment.ChangeStatus(shipment.Id, (int)TargetState);
            await _status.Add(shipment.Id, TargetState);
        }
    }
}
