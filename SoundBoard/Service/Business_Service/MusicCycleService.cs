using AutoMapper;
using Azure;
using Microsoft.EntityFrameworkCore;
using SoundBoard.BussinessObject.DataType;
using SoundBoard.BussinessObject.Dto.MusicCycleTransition;
using SoundBoard.Data.Extensions;
using SoundBoard.Dto.MusicCycles;
using SoundBoard.Dto.MusicItem;
using SoundBoard.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SoundBoard.Service.Business_Service
{
    public class MusicCycleService
        : BusinessService<MusicCycles, GetMusicCycleDto, AddMusicCyclesDto, UpdateMusicCyclesDto>,
            IMusicCycleService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="unitOfWork"></param>
        /// <param name="mapper"></param>
        public MusicCycleService(IUnitOfWork unitOfWork, IMapper mapper) : base(unitOfWork, mapper)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }
        /// <summary>
        /// retrieve the MusicItem repôsitory
        /// </summary>
        /// <returns></returns>
        public IRepository<MusicCycleItem> GetMusicCycleItemRepository()
        {
            return unitOfWork.GetRepository<MusicCycleItem>();
        }
        /// <summary>
        ///  retrieve the Music Transition 
        /// </summary>
        /// <returns></returns>
        public IRepository<MusicCycleTransition> GetMusicCycleTransitionRepository()
        {
            return unitOfWork.GetRepository<MusicCycleTransition>();
        }
        /// <summary>
        /// retrieve musicCycle Repository 
        /// </summary>
        /// <returns></returns>
        protected  override IRepository<MusicCycles> GetRepository()
        {
            return unitOfWork.GetRepository<MusicCycles>();
        }
        #region ITEMS
        /// <summary>
        ///  retrieves all the item linked to this Cycles
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<PaginationResponse<GetMusicCycleItemDto>> GetAllMusicCycleItemByIdAsync(int page, int pageSize, int id)
        {
            try
            {
                //pagination 
                PaginationResponse<MusicCycleItem> response = await GetMusicCycleItemRepository()
                    .GetQueryable().Where(x => x.Id == id)
                    .ToPaginatedListAsync(page,pageSize);
                
                //return final object
                return _mapper.Map<PaginationResponse<GetMusicCycleItemDto>>(response);
            }
            catch (Exception ex)
            {
                return BussinessManager.FailurePage<GetMusicCycleItemDto>(ex, ex.Message);
            }
        }
        /// <summary>
        /// retrieve a musicCycles
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ServiceResponse<GetMusicCycleItemDto>> GetMusicCycleItemAsync(int id)
        {
            try
            {
                //object 
                MusicCycleItem getMusicItemById = await GetMusicCycleItemRepository().GetById(id)
                    ?? throw new NullReferenceException("the music item doesn't Exist");
                if (getMusicItemById.IsDeleted)
                {
                    return BussinessManager.Failure<GetMusicCycleItemDto>(ErrorType.Forbbiden, "you can't take a item back ");
                }
                //Return finalobject
                return BussinessManager.Success<GetMusicCycleItemDto>(
                   _mapper.Map<GetMusicCycleItemDto>(getMusicItemById)
                   );
            }
            catch (Exception ex)
            {
                return BussinessManager.Failure<GetMusicCycleItemDto>(ex, ex.Message);
            }
        }
        /// <summary>
        /// remove a music Cycles from the 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ServiceResponse<GetMusicCycleItemDto>> DeleteMusicCycleItemByIdAsync(int id)
        {
            try
            {
                MusicCycleItem getMusicItemById = await GetMusicCycleItemRepository().GetById(id) 
                    ?? throw new NullReferenceException("the music item doesn't Exist");
                if (getMusicItemById.IsDeleted)
                {
                    return BussinessManager.Failure<GetMusicCycleItemDto>(ErrorType.Bad, "you can't delete an object 2 time ");
                }
                getMusicItemById.UpdatedDate = DateTime.Now;
                getMusicItemById.IsDeleted = true;

                await GetMusicCycleItemRepository().UpdateEntity(getMusicItemById);

                return BussinessManager.Success<GetMusicCycleItemDto>(
                    _mapper.Map<GetMusicCycleItemDto>(getMusicItemById)
                    );
            }
            catch (Exception ex)
            {
                return BussinessManager.Failure<GetMusicCycleItemDto>(ex, ex.Message);
            }
        }
        /// <summary>
        /// Update music Cycles item pre existing
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ServiceResponse<GetMusicCycleItemDto>> UpdateMusicCycleItemAsync(int id,UpdateMusicCycleItemDto payload)
        {
            try
            {
                //retrieve data 
                MusicCycleItem getMusicItemById = await GetMusicCycleItemRepository().GetById(id)
                  ?? throw new NullReferenceException("the music item doesn't Exist");
                
                if (getMusicItemById.IsDeleted)
                {
                    return BussinessManager.Failure<GetMusicCycleItemDto>(ErrorType.Forbbiden, "you can't take a item back ");
                }
                //update status

                getMusicItemById.UpdatedDate= DateTime.Now;

                //final object 
                return BussinessManager.Success<GetMusicCycleItemDto>(
                  _mapper.Map<GetMusicCycleItemDto>(getMusicItemById)
                  );
            }
            catch (Exception ex)
            {
                return BussinessManager.Failure<GetMusicCycleItemDto>(ex, ex.Message);
            }
        }
        public async Task<ServiceResponse<GetMusicCycleItemDto>> AddMusicCycleItemAsync(AddMusicCyclesItemDto payload)
        {
            try
            {
                //verifification 
                bool isActiveOrExist= await GetRepository()
                    .GetQueryable()
                    .Where(sds=>sds.IsDeleted==false && sds.Id==payload.MusicId)
                    .AnyAsync();
                if (!isActiveOrExist)
                {
                    return BussinessManager
                        .Failure<GetMusicCycleItemDto>(ErrorType.Null, "the music cycles doesn't exist inside the applciation ");
                }

                MusicCycleItem musicCycleItemEntity=new MusicCycleItem() 
                {
                    MusicId = payload.MusicId,
                    CreationDate = DateTime.Now,
                    IsDeleted = false,
                    MusicCycleId = payload.MusicId,
                    Position= payload.Position,
                    UpdatedDate = DateTime.Now,
                };
                musicCycleItemEntity =await GetMusicCycleItemRepository().AddEntity(musicCycleItemEntity);

                return BussinessManager.Success(
                    _mapper.Map<GetMusicCycleItemDto>(musicCycleItemEntity)
                    );
            }
            catch (Exception ex)
            {
                return BussinessManager.Failure<GetMusicCycleItemDto>(ex, ex.Message);
            }
        }
        #endregion
        #region TRANSITION
        /// <summary>
        ///  retrieves all the item linked to this Cycles
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<PaginationResponse<GetMusicCycleTransitionDto>> GetAllMusicCycleTransitionByIdAsync(int page, int pageSize, int id)
        {
            try
            {
                //pagination 
                PaginationResponse<MusicCycleTransition> response = await GetMusicCycleTransitionRepository()
                    .GetQueryable()
                    .Where(sd =>sd.Id == id && sd.IsDeleted==false)
                    .ToPaginatedListAsync(page, pageSize);

                //return final object
                return _mapper.Map<PaginationResponse<GetMusicCycleTransitionDto>>(response);
            }
            catch (Exception ex)
            {

                return BussinessManager.FailurePage<GetMusicCycleTransitionDto>(ex, ex.Message);
            }
        }
        /// <summary>
        /// Get the next tranisition from the cycles
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<PaginationResponse<GetMusicCycleTransitionDto>> GetNextTransitionbyIdAsync(int page, int pageSize, int id)
        {
            try
            {
                //pagination 
                PaginationResponse<MusicCycleTransition> response = await GetMusicCycleTransitionRepository()
                    .GetQueryable()
                    .Where(sd => sd.NextCyclesId == id && sd.IsDeleted)
                    .ToPaginatedListAsync(page, pageSize);

                //return final object
                return _mapper.Map<PaginationResponse<GetMusicCycleTransitionDto>>(response);
            }
            catch (Exception ex)
            {
                return BussinessManager.FailurePage<GetMusicCycleTransitionDto>(ex, ex.Message);
            }
        }
        /// <summary>
        /// Get the previous transition from the current cycles 
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<PaginationResponse<GetMusicCycleTransitionDto>> GetPreviousTransitionbyIdAsync(int page, int pageSize, int id)
        {
            try
            {
                //pagination 
                PaginationResponse<MusicCycleTransition> response = await GetMusicCycleTransitionRepository()
                    .GetQueryable()
                    .Where(sd => sd.PreviousCyclesId == id)
                    .ToPaginatedListAsync(page, pageSize);

                //return final object
                return _mapper.Map<PaginationResponse<GetMusicCycleTransitionDto>>(response);
            }
            catch (Exception ex)
            {
                return BussinessManager.FailurePage<GetMusicCycleTransitionDto>(ex, ex.Message);
            }
        }
        /// <summary>
        /// retrieve a musicCycles
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ServiceResponse<GetMusicCycleTransitionDto>> GetMusicCycleTransitionAsync(int id)
        {
            try
            {
                MusicCycleTransition response= await GetMusicCycleTransitionRepository()
                    .GetById(id);
                if (response.IsDeleted)
                {
                    return BussinessManager.Failure<GetMusicCycleTransitionDto>(ErrorType.Forbbiden, "you can't take a item back ");
                }
                return BussinessManager.Success<GetMusicCycleTransitionDto>(
                        _mapper.Map<GetMusicCycleTransitionDto>(response)
                    );
            }
            catch (Exception ex)
            {
                return BussinessManager.Failure<GetMusicCycleTransitionDto>(ex, ex.Message);
            }
        }

        /// <summary>
        /// remove a music Cycles from the 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ServiceResponse<GetMusicCycleTransitionDto>> DeleteMusicCycleTransitionByIdAsync(int id)
        {
            try
            {

                MusicCycleTransition response = await GetMusicCycleTransitionRepository()
                    .GetById(id);
                if (response.IsDeleted)
                {
                    return BussinessManager.Failure<GetMusicCycleTransitionDto>(ErrorType.Forbbiden, "you can't take a item back ");
                }
                response.IsDeleted = true;
                response.UpdatedDate = DateTime.Now;

                await GetMusicCycleTransitionRepository()
                        .UpdateEntity(response);

                return BussinessManager.Success<GetMusicCycleTransitionDto>(
                     _mapper.Map<GetMusicCycleTransitionDto>(response)
                 );
            }
            catch (Exception ex)
            {

                return BussinessManager.Failure<GetMusicCycleTransitionDto>(ex, ex.Message);
            }
        }

        /// <summary>
        /// Update music Cycles item existing
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ServiceResponse<GetMusicCycleTransitionDto>> UpdateMusicCycleTransitionAsync(int id, UpdateMusicCycleTransitionDto payload)
        {
            try
            {
                MusicCycleTransition response = await GetMusicCycleTransitionRepository()
                   .GetById(id);
                if (response.IsDeleted)
                {
                    return BussinessManager.Failure<GetMusicCycleTransitionDto>(ErrorType.Forbbiden, "you can't take a item back ");
                }

                response.NextCyclesId = payload.NextCyclesId;
                response.PreviousCyclesId = payload.PreviousCyclesId;
                response.ConditionExpression = payload.ConditionExpression;
                response.UpdatedDate = DateTime.Now;

                await GetMusicCycleTransitionRepository()
                        .UpdateEntity(response);

                return BussinessManager.Success<GetMusicCycleTransitionDto>(
                     _mapper.Map<GetMusicCycleTransitionDto>(response)
                 );
            }
            catch (Exception ex)
            {
                return BussinessManager.Failure<GetMusicCycleTransitionDto>(ex, ex.Message);
            }
        }

        /// <summary>
        /// Add Music cycles transition  
        /// </summary>
        /// <param name="payload"></param>
        /// <returns></returns>
        public async Task<ServiceResponse<GetMusicCycleTransitionDto>> AddMusicCycleTransition(AddMusicCycleTransitionDto payload)
        {
            try
            {
                MusicCycleTransition transitionEntity= new MusicCycleTransition() 
                {
                    PreviousCyclesId = payload.PreviousCyclesId,
                    ConditionExpression = payload.ConditionExpression,
                    UpdatedDate = DateTime.Now,
                    CreationDate = DateTime.Now,
                    IsDeleted=false,
                    NextCyclesId = payload.NextCyclesId,
                    Priority = payload.Priority,
                };

                await GetMusicCycleTransitionRepository().AddEntity(transitionEntity);
               
                return BussinessManager.Success<GetMusicCycleTransitionDto>(
                    _mapper.Map<GetMusicCycleTransitionDto>(transitionEntity)
                );

            }
            catch (Exception ex)
            {
                return BussinessManager.Failure<GetMusicCycleTransitionDto>(ex, ex.Message);
            }
        }
        #endregion
    }
}
