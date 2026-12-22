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
   public class DelivredShipment : IShipmentStateHandler
    {
        IShipmentCommand _shipment;
        IShipmentStatus _status;
        IUserService _userService;
        public DelivredShipment(IShipmentCommand shipment, IShipmentStatus status,
            IUserService UserService)
        {
            _shipment = shipment;
            _status = status;
            _userService = UserService;
        }
        public ShipmentStatusEnum TargetState { get => ShipmentStatusEnum.Delivered; }
        public async Task HandleState(ShippmentDto shipment)
        {
            await _shipment.ChangeStatus(shipment.Id, (int)TargetState);
            await _status.Add(shipment.Id, TargetState);
        }
   }
    
}
