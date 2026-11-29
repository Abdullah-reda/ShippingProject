using System;
using System.Collections.Generic;
using System.Text;
using Domains;
using BL.Dtos;

namespace BL.Contracts.Shipment
{
    public interface IShippment : IGenericService<TbShippment, ShippmentDto>
    {
        public Task Create(ShippmentDto dto);
        public Task<List<ShippmentDto>> GetShipments();
    }
}
