using System;
using System.Collections.Generic;
using System.Text;
using Domains;
using DAL.Models;
using BL.Dtos;

namespace BL.Contracts.Shipment
{
    public interface IShippment : IGenericService<TbShippment, ShippmentDto>
    {
        public Task Create(ShippmentDto dto);
        public Task Edit(ShippmentDto dto);
        public Task<List<ShippmentDto>> GetShipments();
        public Task<PagedResult<ShippmentDto>> GetShipments(int pageNumber, int pageSize);
        public Task<ShippmentDto> GetShipment(Guid id);
    }
}
