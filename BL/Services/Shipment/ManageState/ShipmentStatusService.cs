using AutoMapper;
using AutoMapper.QueryableExtensions;
using BL.Contract;
using BL.Contract.Shipment;
using BL.Contracts;
using BL.Dtos;
using DAL.Contracts;
using DAL.Models;
using DAL.Repositories;
using Domains;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Shipment.ManageState
{
    public class ShipmentStatusService : GenericService<TbShippmentStatus, ShippmentStatusDto>, IShipmentStatus
    {
        IUnitOfWork _uow;
        IUserService _userService;
        ITableRepository<TbShippmentStatus> _repo;
        IMapper _mapper;
        public ShipmentStatusService(ITableRepository<TbShippmentStatus> repo, IMapper mapper,
             IUserService userService, IUnitOfWork uow) : base(uow, mapper, userService)
        {
            _uow = uow;
            _repo = repo;
            _mapper = mapper;
            _userService = userService;
        }

        public async Task<(bool, Guid)> Add(Guid shipmentId, ShipmentStatusEnum status)
        {
            ShippmentStatusDto oStatus = new ShippmentStatusDto();
            oStatus.ShippmentId = shipmentId;
            oStatus.CurrentState = (int)status;
            var dbObject = _mapper.Map<ShippmentStatusDto, TbShippmentStatus>(oStatus);
            dbObject.CreatedBy = _userService.GetLoggedInUser();
            dbObject.CurrentState = 1;
            return await _repo.Add(dbObject);
        }
    }
}
