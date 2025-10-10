using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SoundBoard.BussinessObject.DataType;
using SoundBoard.BussinessObject.Dto.MusicCycleTransition;
using SoundBoard.Dto.MusicCycles;
using SoundBoard.Dto.MusicItem;

namespace SoundBoard.Service.Interface
{
    public interface IMusicCycleService
        : IBusinessService<
            MusicCycles,
            GetMusicCycleDto,
            AddMusicCyclesDto,
            UpdateMusicCyclesDto
        > {
        #region ITEMS
        /// <summary>
        ///  retrieves all the item linked to this Cycles
        /// </summary>
        /// <param name="page">nombre de page </param>
        /// <param name="pageSize">taille de la pagesize</param>
        /// <param name="id">soundBoardId</param>
        /// <returns></returns>
        Task<PaginationResponse<GetMusicCycleItemDto>> GetAllMusicCycleItemByIdAsync(int page , int pageSize, int id );
        /// <summary>
        /// retrieve a musicCycles
        /// </summary>
        /// <param name="id">id music Cycles</param>
        /// <returns></returns>
        Task<ServiceResponse<GetMusicCycleItemDto>> GetMusicCycleItemAsync(int id);
        /// <summary>
        /// remove a music Cycles from the 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<ServiceResponse<GetMusicCycleItemDto>> DeleteMusicCycleItemByIdAsync(int id);
        /// <summary>
        /// Update music Cycles item pre existing
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<ServiceResponse<GetMusicCycleItemDto>> UpdateMusicCycleItemAsync(int id, UpdateMusicCycleItemDto payload);
        /// <summary>
        /// 
        /// </summary>
        /// <param name="payload"></param>
        /// <returns></returns>
        Task<ServiceResponse<GetMusicCycleItemDto>> AddMusicCycleItemAsync(AddMusicCyclesItemDto payload);
        #endregion

        #region TRANSITION

        /// <summary>
        ///  retrieves all the item linked to this Cycles
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<PaginationResponse<GetMusicCycleTransitionDto>> GetAllMusicCycleTransitionByIdAsync(int page, int pageSize, int id);
        /// <summary>
        /// Get the next tranisition from the cycles
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<PaginationResponse<GetMusicCycleTransitionDto>> GetNextTransitionbyIdAsync(int page, int pageSize, int id);
        /// <summary>
        /// Get the previous transition from the current cycles 
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<PaginationResponse<GetMusicCycleTransitionDto>> GetPreviousTransitionbyIdAsync(int page, int pageSize, int id);
        /// <summary>
        /// retrieve a musicCycles
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<ServiceResponse<GetMusicCycleTransitionDto>> GetMusicCycleTransitionAsync(int id);
        /// <summary>
        /// remove a music Cycles from the 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<ServiceResponse<GetMusicCycleTransitionDto>> DeleteMusicCycleTransitionByIdAsync(int id);
        /// <summary>
        /// Update music Cycles item existing
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<ServiceResponse<GetMusicCycleTransitionDto>> UpdateMusicCycleTransitionAsync(int id, UpdateMusicCycleTransitionDto payload);
        /// <summary>
        /// Add Music cycles transition  
        /// </summary>
        /// <param name="payload"></param>
        /// <returns></returns>
        Task<ServiceResponse<GetMusicCycleTransitionDto>> AddMusicCycleTransition(AddMusicCycleTransitionDto payload);
        #endregion
    }
}
