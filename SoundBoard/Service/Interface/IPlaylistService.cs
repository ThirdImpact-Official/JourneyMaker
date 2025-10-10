
using SoundBoard.BussinessObject.DataType;
using SoundBoard.BussinessObject.Dto.Palylist;
using SoundBoard.BussinessObject.Dto.PlaylistItem;
using SoundBoard.Dto.Palylist;


namespace SoundBoard.Service.Interface
{
    public interface IPlaylistService
        : IBusinessService<Playlist, GetPlaylistDto, AddPlaylistDto, UpdatePlaylistDto> 
    {
        #region Playlist
        /// <summary>
        /// 
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<ServiceResponseList<GetPlaylistSummaryDto>> GetListPlaylistSummaryAsync(Guid userId);
        #endregion

        #region PLAYLISTITEM
        /// <summary>
        /// allow to recover 
        /// </summary>
        /// <returns></returns>
        Task<PaginationResponse<GetPlaylistItemDto>> GetPlaylistItemAsync(int page, int pageSize,int playlistId);
        /// <summary>
        /// Allow to recover a playslist item by id
        /// </summary>
        /// <param name="playlistId"></param>
        /// <returns></returns>
        Task<ServiceResponse<GetPlaylistItemDto>> GetPlaylistItemAsync(int playlistId);
        /// <summary>
        /// Update an existing 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="playlistDto"></param>
        /// <returns></returns>
        Task<ServiceResponse<GetPlaylistItemDto>> UpdatePlaylistItemAsync(int id , UpdatePlaylistItemDto playlistDto);
        /// <summary>
        /// remove an playlist item by id  
        /// </summary>
        /// <param name="playlistId"></param>
        /// <returns></returns>
        Task<ServiceResponse<GetPlaylistItemDto>> DeletePlaylistItemAsync(int playlistId);
        /// <summary>
        /// AddPlaylist item 
        /// </summary>
        /// <param name="playlistId"></param>
        /// <returns></returns>
        Task<ServiceResponse<GetPlaylistItemDto>> AddPlaylistItemAsync(AddPlaylistItemDto playlistDt);
        #endregion
    }
}
