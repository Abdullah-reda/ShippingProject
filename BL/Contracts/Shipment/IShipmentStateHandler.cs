using BL.Dtos;
using BL.Services.Shipment.ManageState;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Shipment
{
    public interface IShipmentStateHandler
    {
        public ShipmentStatusEnum TargetState { get; }
        public Task HandleState(ShippmentDto shipment);
    }
}
