using BL.Dtos;
using BL.Services.Shipment.ManageState;
using DAL.Models;
using Domains;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts
{
    public interface IShipmentStatus : IGenericService<TbShippmentStatus,ShippmentStatusDto>
    {
        public Task<(bool, Guid)> Add(Guid shipmentId, ShipmentStatusEnum status);
    }
}
