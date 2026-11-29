using System;
using System.Collections.Generic;
using System.Text;
using BL.Dtos;

namespace BL.Contracts
{
    public interface IRefreshTokenRetriver
    {
        public RefreshTokenDto GetByToken(string token);
    }
}
