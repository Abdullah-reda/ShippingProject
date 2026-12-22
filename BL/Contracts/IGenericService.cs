using BL.Dtos.Base;
using Domains;
using System;
using System.Collections.Generic;

namespace BL.Contracts
{
    public interface IGenericService<T, DTO>
    where T : BaseTable
    where DTO : BaseDto
    {
        Task<List<DTO>> GetAll();

        Task<DTO?> GetById(Guid id);

        Task< bool> Add(DTO entity);
        bool Add(DTO entity, out Guid id);

        Task<bool> Update(DTO entity, Guid userId);

        Task<bool> ChangeStatus(Guid id, int status = 1); 
    }
}