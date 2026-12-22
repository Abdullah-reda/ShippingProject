using AutoMapper;
using BL.Contracts;
using BL.Dtos.Base;
using DAL.Contracts;
using DAL.Repositories;
using Domains;
using System;
using System.Collections.Generic;

namespace BL.Services
{
    public class GenericService<T, DTO> : IGenericService<T, DTO> where T : BaseTable where DTO : BaseDto   
    {
        private readonly ITableRepository<T> _repository; 
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _UnitOfWork;
        private readonly IUserService _userService;
        public GenericService(ITableRepository<T> repo, IMapper mapper,
            IUserService userService)
        {
            _repository = repo;
            _mapper = mapper;
            _userService = userService;
        }
        public GenericService(IUnitOfWork unitofwork, IMapper mapper,
            IUserService userService)
        {
            _UnitOfWork = unitofwork;
            _repository = unitofwork.Repository<T>();
            _mapper = mapper;
            _userService = userService;
        }

        public async Task<List<DTO>> GetAll()
        {
            var list = await _repository.GetAll();
            return _mapper.Map<List<T>, List<DTO>>(list);
        }

        public async Task<DTO?> GetById(Guid id)
        {
            var entity = await _repository.GetById(id);
            return _mapper.Map<T, DTO>(entity);
        }

        public async Task<bool> Add(DTO entity) 
        {
            var dbObject = _mapper.Map<DTO, T>(entity);
            dbObject.CreatedBy = _userService.GetLoggedInUser();
            dbObject.CurrentState = 1;
            var (success, id) = await _repository.Add(dbObject);
            return success;
        }

        public bool Add(DTO entity, out Guid id)
        {
            var dbObject = _mapper.Map<DTO, T>(entity);
            dbObject.CreatedBy = _userService.GetLoggedInUser();
            dbObject.CurrentState = 1;
            return _repository.Add(dbObject, out id);
        }

        public async Task<bool> Update(DTO dto, Guid userId)
        {
            var dbEntity = await _repository.GetById(dto.Id);

            if (dbEntity == null)
                return false;

            _mapper.Map(dto, dbEntity);

            dbEntity.UpdatedBy = userId;

            return await _repository.Update(dbEntity);
        }


        public async Task<bool> ChangeStatus(Guid id, int status = 1)
        {
            return await _repository.ChangeStatus(id, status);
        }
    }
}