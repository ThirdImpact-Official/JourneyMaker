using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using AutoMapper;
using Azure;
using Microsoft.EntityFrameworkCore;
using SoundBoard.BussinessObject.DataType;

using SoundBoard.Data.Extensions;
using SoundBoard.Repository.Interface;

namespace SoundBoard.Service
{
    public abstract class BusinessService<TEntity, TGetDto, TAddDto, TUpdateDto>
        : IBusinessService<TEntity, TGetDto, TAddDto, TUpdateDto>
        where TEntity : BaseEntity
        where TGetDto : class
        where TAddDto : class
        where TUpdateDto : class
    {
        protected readonly IMapper _mapper;
        private IUnitOfWork unitOfWork;

        public BusinessService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        /// <summary>
        /// Get Repository
        /// </summary>
        /// <returns></returns>
        protected abstract IRepository<TEntity> GetRepository();

        public virtual async Task<ServiceResponseList<TGetDto>> GetAllAsync()
        {
            ServiceResponseList<TGetDto> response = new ServiceResponseList<TGetDto>();
            try
            {
                var entities = await GetRepository().GetQueryable().ToListAsync();
                response.Data = _mapper.Map<List<TGetDto>>(entities);
                response.Message = "�l�ments r�cup�r�s avec succ�s";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"Erreur lors de la r�cup�ration : {ex.Message}";
            }
            return response;
        }

        public virtual async Task<ServiceResponse<TGetDto>> GetByIdAsync(int id)
        {
            ServiceResponse<TGetDto> response = new ServiceResponse<TGetDto>();
            try
            {
                var entity = await GetRepository().GetById(id);
                if (entity == null)
                {
                    response.Success = false;
                    response.Message = "�l�ment non trouv�";
                    return response;
                }

                response.Data = _mapper.Map<TGetDto>(entity);
                response.Message = "�l�ment r�cup�r� avec succ�s";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"Erreur lors de la r�cup�ration : {ex.Message}";
            }
            return response;
        }

        public virtual async Task<ServiceResponse<TGetDto>> AddAsync(TAddDto addDto)
        {
            ServiceResponse<TGetDto> response = new ServiceResponse<TGetDto>();
            try
            {
                TEntity entity = _mapper.Map<TEntity>(addDto);

                entity.CreationDate = DateTime.Now;
                entity.UpdatedDate = DateTime.Now;

                var addedEntity = await GetRepository().AddEntity(entity);

                response.Data = _mapper.Map<TGetDto>(addedEntity);

                response.Message = "�l�ment ajout� avec succ�s";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"Erreur lors de l'ajout : {ex.Message}";
            }
            return response;
        }

        public virtual async Task<ServiceResponse<TGetDto>> UpdateAsync(
            int id,
            TUpdateDto updateDto
        )
        {
            ServiceResponse<TGetDto> response = new ServiceResponse<TGetDto>();
            try
            {
                var existingEntity = await GetRepository().GetById(id);
                if (existingEntity == null)
                {
                    response.Success = false;
                    response.Message = "�l�ment non trouv�";
                    return response;
                }

                TEntity entity = _mapper.Map<TEntity>(updateDto);
                entity.UpdatedDate = DateTime.Now;
                var updatedEntity = await GetRepository().UpdateEntity(entity);

                response.Data = _mapper.Map<TGetDto>(updatedEntity);
                response.Message = "�l�ment mis � jour avec succ�s";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"Erreur lors de la mise � jour : {ex.Message}";
            }
            return response;
        }

        public virtual async Task<ServiceResponse<TGetDto>> DeleteAsync(int id)
        {
            ServiceResponse<TGetDto> response = new ServiceResponse<TGetDto>();
            try
            {
                response.Data = _mapper.Map<TGetDto>(await GetRepository().DeleteEntity(id));
                if (response.Data is null)
                {
                    response.Success = false;
                    response.Message = "�l�ment non trouv�";
                    return response;
                }

                response.Message = "�l�ment supprim� avec succ�s";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"Erreur lors de la suppression : {ex.Message}";
            }
            return response;
        }

        /// <summary>
        /// Get all Entities by page
        /// </summary>
        /// <param name="pageNumber"></param>
        /// <param name="pageSize"></param>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public async Task<PaginationResponse<TGetDto>> GetPageAsync(
            int pageNumber,
            int pageSize,
            Expression<Func<TEntity, bool>>? predicate = null
        )
        {
            PaginationResponse<TGetDto> response = new PaginationResponse<TGetDto>();
            try
            {
                IQueryable<TEntity> query = GetRepository().GetQueryable();
                Expression<Func<TEntity, bool>>? predicateMeth = null;

                if (predicate != null)
                {
                    predicateMeth = predicate;
                }
                
                return await query.ToPaginatedListAsync<TEntity,TGetDto>( pageNumber, pageSize,predicateMeth,_mapper);
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"Erreur lors de la suppression : {ex.Message}";
            }
            return response;
        }
    }
}
