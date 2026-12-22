using BL.Contracts.Shipment;
using BL.Services.Shipment.ManageState;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contract.Shipment
{
    public interface IShipmentStateHandlerFactory
    {
        IShipmentStateHandler GetHandler(ShipmentStatusEnum status);
    }

}
