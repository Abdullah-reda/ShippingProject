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
    public class RefreshTokenRetriverService : IRefreshTokenRetriver
    {
        private readonly ITableRepository<TbRefreshTokens> _repo;
        private readonly IMapper _mapper;
        public RefreshTokenRetriverService(ITableRepository<TbRefreshTokens> repository, IMapper mapper)
        {
            _repo = repository;
            _mapper = mapper;
        }
        public RefreshTokenDto GetByToken(string token)
        {
            var refreshToken = _repo.GetFirstOrDefault(a => a.Token == token);
            return _mapper.Map<TbRefreshTokens, RefreshTokenDto>(refreshToken);
        }
    }
}
