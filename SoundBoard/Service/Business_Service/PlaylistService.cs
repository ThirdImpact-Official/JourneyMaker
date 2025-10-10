
using Microsoft.EntityFrameworkCore;
using SoundBoard.BussinessObject.DataType;
using SoundBoard.BussinessObject.Dto.Palylist;
using SoundBoard.BussinessObject.Dto.PlaylistItem;
using SoundBoard.Data.Extensions;
using SoundBoard.Dto.Palylist;
using SoundBoard.Models;

namespace SoundBoard.Service.Business_Service
{
    public class PlaylistService
        : BusinessService<Playlist, GetPlaylistDto, AddPlaylistDto, UpdatePlaylistDto>, IPlaylistService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="unitOfWork"></param>
        /// <param name="mapper"></param>
        public PlaylistService(IUnitOfWork unitOfWork, IMapper mapper)
            : base(unitOfWork, mapper)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="playlistId"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<ServiceResponse<GetPlaylistItemDto>> DeletePlaylistItemAsync(int playlistId)
        {
            try
            {
                PlaylistItem getPlaylistbyId = await GetPlaylistItemrepository()
                    .GetById(playlistId);

                getPlaylistbyId.IsDeleted=true;
                getPlaylistbyId.UpdatedDate = DateTime.Now;

                return (ServiceResponse<GetPlaylistItemDto>)BussinessManager
                    .Success(_mapper.Map<GetPlaylistItemDto>(getPlaylistbyId));
            }
            catch (Exception ex)
            {
                return BussinessManager
                    .Failure<GetPlaylistItemDto>(ex);
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<ServiceResponseList<GetPlaylistSummaryDto>> GetListPlaylistSummaryAsync(Guid userId)
        {
            try
            {
                List<Playlist> paginationResponse = await GetRepository()
                    .GetQueryable()
                    .Include(ze=>ze.Items)
                    .Where(sd => sd.UserId == userId.ToString())
                    .ToListAsync();

                return BussinessManager
                    .SuccessList<GetPlaylistSummaryDto>(
                        _mapper.Map<List<GetPlaylistSummaryDto>>(paginationResponse)
                    );     
            }
            catch (Exception ex)
            {
                return BussinessManager
                    .FailureList<GetPlaylistSummaryDto>(ex);

            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="playlistId"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<ServiceResponse<GetPlaylistItemDto>> GetPlaylistItemAsync(int playlistId)
        {
            try
            {
                return (ServiceResponse<GetPlaylistItemDto>)BussinessManager.Success(
                    _mapper.Map<GetPlaylistItemDto>(
                        await GetPlaylistItemrepository()
                        .GetById(playlistId)
                    )
                );
            }
            catch (Exception ex)
            {
                return (ServiceResponse<GetPlaylistItemDto>)BussinessManager.Failure<GetPlaylistItemDto>(ex);
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="playlistId"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<PaginationResponse<GetPlaylistItemDto>> GetPlaylistItemAsync(int page, int pageSize, int playlistId)
        {
            try
            {
                PaginationResponse<PlaylistItem> paginationResponse = await GetPlaylistItemrepository()
                    .GetQueryable().Where(x=>x.PlaylistId == playlistId)
                    .ToPaginatedListAsync(page, pageSize);

                return _mapper.Map<PaginationResponse<GetPlaylistItemDto>>(paginationResponse);
            }
            catch (Exception ex) { 
               return (PaginationResponse<GetPlaylistItemDto>)
                    BussinessManager.FailurePage<GetPlaylistItemDto>(ex); 
            }

        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="playlistDto"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<ServiceResponse<GetPlaylistItemDto>> UpdatePlaylistItemAsync(int id, UpdatePlaylistItemDto playlistDto)
        {
            ServiceResponse<GetPlaylistDto> response = new ServiceResponse<GetPlaylistDto>();
            try
            {
                PlaylistItem getPlaylistbyId= await GetPlaylistItemrepository().GetById(id);
                


                getPlaylistbyId.UpdatedDate = DateTime.Now;
                
                return (ServiceResponse<GetPlaylistItemDto>)
                    BussinessManager.Success<GetPlaylistItemDto>(
                    _mapper.Map<GetPlaylistItemDto>(getPlaylistbyId)
                    );
            }
            catch (Exception ex)
            {
                return (ServiceResponse<GetPlaylistItemDto>)
                    BussinessManager.Failure<GetPlaylistItemDto>(ex);
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="playlistId"></param>
        /// <returns></returns>
        public async Task<ServiceResponse<GetPlaylistItemDto>> AddPlaylistItemAsync(AddPlaylistItemDto playlistDto)
        {
            try
            {
                if (playlistDto.PlaylistId <= 0)
                {
                  return (ServiceResponse<GetPlaylistItemDto>) BussinessManager.Failure<GetPlaylistItemDto>(ErrorType.Null, "playlistId is not valid ");
                }

                PlaylistItem playlist = new PlaylistItem()
                {
                    CreationDate = DateTime.Now,
                    IsDeleted = false,
                    PlaylistId = playlistDto.PlaylistId,
                };

                if (playlistDto.MusicId != null)
                {
                    playlist.MusicId = playlistDto.MusicId.Value;
                }
                else if (playlistDto.SoundEffectId != null && playlistDto.MusicId != null)
                {
                    playlistDto.SoundEffectId = playlistDto.SoundEffectId.Value;
                }
                else
                {
                    return (ServiceResponse<GetPlaylistItemDto>)BussinessManager
                        .Failure<GetPlaylistItemDto>(ErrorType.Null, "music id and/or sound effect id is not valid ");
                }

                _ = await GetPlaylistItemrepository().AddEntity(playlist);  
                return (ServiceResponse<GetPlaylistItemDto>)
                    BussinessManager.Success<GetPlaylistItemDto>(
                        _mapper.Map<GetPlaylistItemDto>(playlist)
                        );
            }
            catch (Exception ex)
            {

                return (ServiceResponse<GetPlaylistItemDto>)
                    BussinessManager.Failure<GetPlaylistItemDto>(ex);
            }
        }
        /// <summary>
        /// Get Repository
        /// </summary>
        /// <returns></returns>
        protected  override IRepository<Playlist> GetRepository()
        {
            return this.unitOfWork.GetRepository<Playlist>();
        }
        /// <summary>
        /// Get Repository Playslit Item
        /// </summary>
        /// <returns></returns>
        protected IPlaylistItemRepository GetPlaylistItemrepository()
        {
            return (IPlaylistItemRepository) this.unitOfWork.GetRepository<PlaylistItem>();
        }
    }
}
