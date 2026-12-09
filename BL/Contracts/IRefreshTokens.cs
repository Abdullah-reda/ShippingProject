using System;
using System.Collections.Generic;
using System.Text;
using Domains;
using BL.Dtos;

namespace BL.Contracts
{
    public interface IRefreshTokens : IGenericService<TbRefreshTokens, RefreshTokenDto>
    {
        public Task<bool> Refresh(RefreshTokenDto tokenDto);
    }
}
