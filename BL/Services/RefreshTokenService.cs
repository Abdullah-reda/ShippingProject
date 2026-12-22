using AutoMapper;
using BL.Contracts;
using BL.Dtos;
using DAL.Contracts;
using DAL.Repositories;
using Domains;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services
{
    public class RefreshTokenService : GenericService<TbRefreshTokens, RefreshTokenDto>, IRefreshTokens
    {
        private readonly ITableRepository<TbRefreshTokens> _repo;
        private readonly IMapper _mapper;
        public RefreshTokenService(ITableRepository<TbRefreshTokens> repository, IMapper mapper, IUserService userService) 
            : base(repository, mapper, userService)
        {
            _repo = repository;
            _mapper = mapper;
        }
        public async Task<bool> Refresh(RefreshTokenDto tokenDto)
        {
            var tokenList = await _repo.GetList(a => a.UserId == tokenDto.UserId && a.CurrentState == 1);
            foreach (var dbToken in tokenList)
            {
                await _repo.ChangeStatus(dbToken.Id, 2);
            }

            //var dbTokens = _mapper.Map<RefreshTokenDto, TbRefreshTokens>(tokenDto);
            //_repo.Add(dbTokens);
           await Add(tokenDto);
            return true;
        }
    }
}
