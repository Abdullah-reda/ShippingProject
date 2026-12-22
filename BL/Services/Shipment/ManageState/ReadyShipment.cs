using AutoMapper;
using BL.Contract;
using BL.Contracts;
using BL.Contracts.Shipment;
using BL.Dtos;
using BL.Services.Shipment.ManageState;
using Domains;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services
{
    public class ReadyShipment : IShipmentStateHandler
    {
        IShipmentCommand _shipment;
        IShipmentStatus _status;
        IUserService _userService;
        public ReadyShipment(IShipmentCommand shipment, IShipmentStatus status,
            IUserService UserService) 
        {
            _shipment=shipment;
            _status=status;
            _userService=UserService;
        }

        public ShipmentStatusEnum TargetState { get => ShipmentStatusEnum.ReadyForShip; }

        public async Task HandleState(ShippmentDto shipment)
        {
            var userId = _userService.GetLoggedInUser();
            await _shipment.EditFields(shipment.Id, a =>
            {
                a.CarrierId = shipment.CarrierId;
                a.CurrentState = (int)TargetState;
                a.UpdatedBy = userId;
                a.UpdatedDate = DateTime.UtcNow;
            });
            await _shipment.ChangeStatus(shipment.Id, (int)TargetState);
            await _status.Add(shipment.Id, TargetState);
        }
    }
}
