using BL.Contracts;
using BL.Dtos;
using DAL.Contracts;
using Domains;
using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;

namespace BL.Services
{
    public class PackageTypeService : GenericService<TbPackageType, PackageTypeDto>, IPackageType
    {
        public PackageTypeService(ITableRepository<TbPackageType> repository, IMapper mapper, IUserService userService)
            : base(repository, mapper, userService)
        {
        }
    }
}
