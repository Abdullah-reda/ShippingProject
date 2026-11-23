using System;
using System.Collections.Generic;
using System.Text;
using Domains;
using DAL.Contracts;
using BL.Contracts;
using BL.Dtos;
using AutoMapper;

namespace BL.Services
{
    public class UserReceiverService : GenericService<TbUserReceiver, UserReceiverDto>, IUserReceiver
    {
        IUnitOfWork _uow;
        public UserReceiverService(ITableRepository<TbUserReceiver> repo, IMapper mapper,
             IUserService userService, IUnitOfWork uow) : base(uow, mapper, userService)
        {
            _uow = uow;
        }
    }
}
