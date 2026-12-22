using AutoMapper;
using AutoMapper.QueryableExtensions;
using BL.Contract;
using BL.Contract.Shipment;
using BL.Contracts;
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
    public class ShipmentQueryService : GenericService<TbShippment, ShippmentDto>, IShipmentQuery
    {
        IUserService _userService;
        ITableRepository<TbShippment> _repo;
        public ShipmentQueryService(ITableRepository<TbShippment> repo, IMapper mapper,
             IUserService userService) : base(repo, mapper, userService)
        {
            _repo = repo;
            _userService = userService;
        }

        public async Task<List<ShippmentDto>> GetShipments()
        {
            try
            {
                var userId = _userService.GetLoggedInUser();

                var shipments = await _repo.GetList(
                    filter: a => a.CreatedBy == userId,
                    selector: a => new ShippmentDto
                    {
                        Id = a.Id,
                        ShippingDate = a.ShippingDate,
                        PickupDate = a.PickupDate,
                        SenderId = a.SenderId,
                        ReceiverId = a.ReceiverId,
                        CurrentState = a.CurrentState,
                        ShippingTypeId = a.ShippingTypeId,
                        PackageTypeId = a.PackageTypeId,
                        Width = a.Width,
                        Height = a.Height,
                        Weight = a.Weight,
                        Length = a.Length,
                        PackageValue = a.PackageValue,
                        ShippingRate = a.ShippingRate,
                        PaymentMethodId = a.PaymentMethodId,
                        UserSubscriptionId = a.UserSubscriptionId,
                        TrackingNumber = a.TrackingNumber,
                        ReferenceId = a.ReferenceId,

                        UserSender = new UserSebderDto
                        {
                            Id = a.Sender.Id,
                            SenderName = a.Sender.SenderName,
                            Email = a.Sender.Email,
                            Phone = a.Sender.Phone
                        },
                        UserReceiver = new UserReceiverDto
                        {
                            Id = a.Receiver.Id,
                            ReceiverName = a.Receiver.ReceiverName,
                            Email = a.Receiver.Email,
                            Phone = a.Receiver.Phone
                        }
                    },
                    orderBy: a => a.CreatedDate,
                    isDescending: true,
                    a => a.Sender, a => a.Receiver
                );

                return shipments;
            }
            catch (Exception ex)
            {
                throw new Exception("Error while getting shipments", ex);
            }
        }

        public async Task<PagedResult<ShippmentDto>> GetShipments(int pageNumber, int pageSize, bool isUserData, ShipmentStatusEnum? status)
        {
            try
            {
                int? nStatus = 0;
                if (status == null)
                    nStatus = null;
                else
                    nStatus = (int)status;

                var userId = _userService.GetLoggedInUser();

                var result = await _repo.GetPagedList(
                    pageNumber: pageNumber,
                    pageSize: pageSize,
                    filter: a => (a.CreatedBy == userId || !isUserData) && (a.CurrentState == nStatus || nStatus == null) && (a.CurrentState > 0),
                     selector: a => new ShippmentDto
                     {
                         Id = a.Id,
                         ShippingDate = a.ShippingDate,
                         PickupDate = a.PickupDate,
                         SenderId = a.SenderId,
                         ReceiverId = a.ReceiverId,
                         CurrentState = a.CurrentState,
                         ShippingTypeId = a.ShippingTypeId,
                         PackageTypeId = a.PackageTypeId,
                         Width = a.Width,
                         Height = a.Height,
                         Weight = a.Weight,
                         Length = a.Length,
                         PackageValue = a.PackageValue,
                         ShippingRate = a.ShippingRate,
                         PaymentMethodId = a.PaymentMethodId,
                         UserSubscriptionId = a.UserSubscriptionId,
                         TrackingNumber = a.TrackingNumber,
                         ReferenceId = a.ReferenceId,

                         UserSender = new UserSebderDto
                         {
                             Id = a.Sender.Id,
                             SenderName = a.Sender.SenderName,
                             Email = a.Sender.Email,
                             Phone = a.Sender.Phone
                         },
                         UserReceiver = new UserReceiverDto
                         {
                             Id = a.Receiver.Id,
                             ReceiverName = a.Receiver.ReceiverName,
                             Email = a.Receiver.Email,
                             Phone = a.Receiver.Phone
                         }
                     },
                    orderBy: a => a.CreatedDate,
                    isDescending: true,
                    a => a.Sender, a => a.Receiver
                );

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("Error while getting shipments", ex);
            }
        }
        public async Task<PagedResult<ShippmentDto>> GetAllShipments(int pageNumber, int pageSize)
        {
            try
            {

                var result = await _repo.GetPagedList(
                    pageNumber: pageNumber,
                    pageSize: pageSize,
                    filter: a => a.CurrentState > 0,
                    selector: a => new ShippmentDto
                    {
                        Id = a.Id,
                        ShippingDate = a.ShippingDate,
                        PickupDate = a.PickupDate,
                        SenderId = a.SenderId,
                        ReceiverId = a.ReceiverId,
                        CurrentState = a.CurrentState,
                        ShippingTypeId = a.ShippingTypeId,
                        PackageTypeId = a.PackageTypeId,
                        Width = a.Width,
                        Height = a.Height,
                        Weight = a.Weight,
                        Length = a.Length,
                        PackageValue = a.PackageValue,
                        ShippingRate = a.ShippingRate,
                        PaymentMethodId = a.PaymentMethodId,
                        UserSubscriptionId = a.UserSubscriptionId,
                        TrackingNumber = a.TrackingNumber,
                        ReferenceId = a.ReferenceId,

                        UserSender = new UserSebderDto
                        {
                            Id = a.Sender.Id,
                            SenderName = a.Sender.SenderName,
                            Email = a.Sender.Email,
                            Phone = a.Sender.Phone
                        },
                        UserReceiver = new UserReceiverDto
                        {
                            Id = a.Receiver.Id,
                            ReceiverName = a.Receiver.ReceiverName,
                            Email = a.Receiver.Email,
                            Phone = a.Receiver.Phone
                        }
                    },
                    orderBy: a => a.CreatedDate,
                    isDescending: true,
                    a => a.Sender, a => a.Receiver
                );

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("Error while getting shipments", ex);
            }
        }

        public async Task<ShippmentDto> GetShipment(Guid id)
        {
            try
            {
                // var userId = _userService.GetLoggedInUser();

                var shipments = await _repo.GetList(
                    filter: a => a.Id == id, //&& a.CreatedBy == userId,
                    selector: a => new ShippmentDto
                    {
                        Id = a.Id,
                        ShippingDate = a.ShippingDate,
                        PickupDate = a.PickupDate,
                        SenderId = a.SenderId,
                        ReceiverId = a.ReceiverId,
                        CurrentState = a.CurrentState,
                        ShippingTypeId = a.ShippingTypeId,
                        PackageTypeId = a.PackageTypeId,
                        Width = a.Width,
                        Height = a.Height,
                        Weight = a.Weight,
                        Length = a.Length,
                        PackageValue = a.PackageValue,
                        ShippingRate = a.ShippingRate,
                        PaymentMethodId = a.PaymentMethodId,
                        UserSubscriptionId = a.UserSubscriptionId,
                        TrackingNumber = a.TrackingNumber,
                        ReferenceId = a.ReferenceId,

                        UserSender = new UserSebderDto
                        {
                            Id = a.Sender.Id,
                            SenderName = a.Sender.SenderName,
                            Email = a.Sender.Email,
                            Phone = a.Sender.Phone,
                            Address = a.Sender.Address,
                            ContactName = a.Sender.ContactName,
                            PostalCode = a.Sender.PostalCode,
                            AddressLine2 = a.Sender.AddressLine2,
                            CityId = a.Sender.CityId,
                            CountryId = a.Sender.City.CountryId
                        },
                        UserReceiver = new UserReceiverDto
                        {
                            Id = a.Receiver.Id,
                            ReceiverName = a.Receiver.ReceiverName,
                            Email = a.Receiver.Email,
                            Phone = a.Receiver.Phone,
                            Address = a.Receiver.Address,
                            ContactName = a.Receiver.ContactName,
                            PostalCode = a.Receiver.PostalCode,
                            AddressLine2 = a.Receiver.AddressLine2,
                            CityId = a.Receiver.CityId,
                            CountryId = a.Receiver.City.CountryId
                        }
                    },
                    orderBy: a => a.CreatedDate,
                    isDescending: true,
                    a => a.Sender,
                    a => a.Sender.City,
                    a => a.Sender.City.Country,
                    a => a.Receiver,
                    a => a.Receiver.City,
                    a => a.Receiver.City.Country
                );

                return shipments.FirstOrDefault();
            }
            catch (Exception ex)
            {
                throw new Exception("Error while getting shipment", ex);
            }
        }
    }
}
