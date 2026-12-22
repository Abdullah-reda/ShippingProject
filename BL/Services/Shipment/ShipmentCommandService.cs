using AutoMapper;
using AutoMapper.QueryableExtensions;
using BL.Contract;
using BL.Contract.Shipment;
using BL.Contracts;
using BL.Contracts.Shipment;
using BL.Dtos;
using BL.Services.Shipment;
using BL.Services.Shipment.ManageState;
using DAL.Contracts;
using DAL.Models;
using DAL.Repositories;
using Domains;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services
{
    public class ShipmentCommandService : GenericService<TbShippment, ShippmentDto>, IShipmentCommand
    {
        IUserReceiver _userReceiver;
        IUserSebder _userSender;
        ITrackingNumberCreator _trackingCreator;
        IRateCalculator _rateCalculator;
        IUnitOfWork _uow;
        IUserService _userService;
        ITableRepository<TbShippment> _repo;
        IMapper _mapper;
        IShipmentStatus _shipmentStatus;
        public ShipmentCommandService(ITableRepository<TbShippment> repo, IMapper mapper,
             IUserService userService, IUserReceiver userReceiver,
             IUserSebder userSender, ITrackingNumberCreator trackingCreator
            , IRateCalculator rateCalculator, IShipmentStatus shipmentStatus, IUnitOfWork uow) : base(uow, mapper, userService)
        {
            _uow = uow;
            _repo = repo;
            _mapper = mapper;
            _userReceiver = userReceiver;
            _userSender = userSender;
            _trackingCreator = trackingCreator;
            _rateCalculator = rateCalculator;
            _userService = userService;
            _shipmentStatus = shipmentStatus;
        }

        public async Task Create(ShippmentDto dto)
        {
            try
            {
                await _uow.BeginTransactionAsync();
                // create tracking number
                dto.TrackingNumber = _trackingCreator.Create(dto);
                // calculate date
                dto.ShippingRate = _rateCalculator.Calculate(dto);

                var userId = _userService.GetLoggedInUser();
                // save sender
                if (dto.SenderId == Guid.Empty)
                {
                    Guid gSenderId = Guid.Empty;
                    dto.UserSender.UserId = userId;
                    _userSender.Add(dto.UserSender, out gSenderId);
                    dto.SenderId = gSenderId;
                }
                // save receiver
                if (dto.ReceiverId == Guid.Empty)
                {
                    Guid gReciverId = Guid.Empty;
                    dto.UserReceiver.UserId = userId;
                    _userReceiver.Add(dto.UserReceiver, out gReciverId);
                    dto.ReceiverId = gReciverId;
                }
                // save shipment
                Guid gShipmentId = Guid.Empty;
                this.Add(dto, out gShipmentId);
                // add shipment status
                ShippmentStatusDto status = new ShippmentStatusDto();
                status.ShippmentId = gShipmentId;
                status.CurrentState = (int)ShipmentStatusEnum.Created;
                await _shipmentStatus.Add(status);

                await _uow.CommitAsync();
            }
            catch (Exception ex)
            {
                await _uow.RollbackAsync();
            }
        }
        public async Task Edit(ShippmentDto dto)
        {
            var userId = _userService.GetLoggedInUser();
            try
            {
                await _uow.BeginTransactionAsync();
                // calculate date
                dto.ShippingRate = _rateCalculator.Calculate(dto);
                // save sender
                dto.UserSender.Id = dto.SenderId;
                await _userSender.Update(dto.UserSender, dto.UserSender.Id);
                // save receiver
                dto.UserReceiver.Id = dto.ReceiverId;
                await _userReceiver.Update(dto.UserReceiver, dto.UserReceiver.Id);
                // save shipment
                await this.Update(dto, userId);
                await _uow.CommitAsync();
            }
            catch (Exception ex)
            {
                await _uow.RollbackAsync();
                throw new Exception();
            }
        }

        public async Task EditFields(Guid id, Action<TbShippment> updateAction)
        {
            await _repo.Update(id, updateAction);
        }
    }
}
