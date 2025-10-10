using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SoundBoard.BussinessObject.DataType;
using SoundBoard.BussinessObject.Dto.PlaylistItem;
using SoundBoard.Dto.Palylist;

namespace SoundBoard.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PlaylistController : GenericController<Playlist, GetPlaylistDto, AddPlaylistDto, UpdatePlaylistDto>
{
    private readonly IPlaylistService _service;

    public PlaylistController(IPlaylistService service)
        : base(service)
    {
        _service = service;
    }

    /// <summary>
    /// Récupère les items d'une playlist spécifique
    /// </summary>
    [HttpGet("item/palyslit/{playlistId}")]
    public async Task<ActionResult<PaginationResponse<GetPlaylistItemDto>>> GetByPlaylist(
        int playlistId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        try
        {
            PaginationResponse<GetPlaylistItemDto> response = await _service.GetPlaylistItemAsync(page, pageSize,
               playlistId);
            return HttpManager.HandleRequest(response);
        }
        catch (Exception ex)
        {
            return await HttpManager.BadPageError<GetPlaylistItemDto>(ex);
        }
    }
    /// <summary>
    /// Récupère les items d'une playlist spécifique
    /// </summary>
    [HttpGet("item/{playlistId}")]
    public async Task<ActionResult<ServiceResponse<GetPlaylistItemDto>>> GetByPlaylistById(
        int playlistId)
    {
        try
        {
            ServiceResponse<GetPlaylistItemDto> response = await _service.GetPlaylistItemAsync(playlistId);
            return HttpManager.HandleRequest(response);
        }
        catch (Exception ex)
        {
            return await HttpManager.BadError<GetPlaylistItemDto>(ex);
        }
    }
    /// <summary>
    /// Récupère les items d'une playlist spécifique
    /// </summary>
    [HttpPost("item")]
    public async Task<ActionResult<ServiceResponse<GetPlaylistItemDto>>> CreatePlayslitItem(
       [FromBody] AddPlaylistItemDto payload)
    {
        try
        {
            ServiceResponse<GetPlaylistItemDto> response = await _service.AddPlaylistItemAsync(payload);
            return HttpManager.HandleRequest(response);
        }
        catch (Exception ex)
        {
            return await HttpManager.BadError<GetPlaylistItemDto>(ex);
        }
    }
    /// <summary>
    /// Récupère les items d'une playlist spécifique
    /// </summary>
    [HttpPut("item/{id}")]
    public async Task<ActionResult<ServiceResponse<GetPlaylistItemDto>>> UpdatePlayslitItem(int id,
       [FromBody] UpdatePlaylistItemDto payload)
    {
        try
        {
            ServiceResponse<GetPlaylistItemDto> response = await _service.UpdatePlaylistItemAsync(id,payload);
            return HttpManager.HandleRequest(response);
        }
        catch (Exception ex)
        {
            return await HttpManager.BadError<GetPlaylistItemDto>(ex);
        }
    }
    /// <summary>
    /// Récupère les items d'une playlist spécifique
    /// </summary>
    [HttpDelete("item/{playlitId}")]
    public async Task<ActionResult<ServiceResponse<GetPlaylistItemDto>>> DeletePlayslitItem(
       int playlistId)
    {
        try
        {
            ServiceResponse<GetPlaylistItemDto> response = await _service.DeletePlaylistItemAsync(playlistId);
            return HttpManager.HandleRequest(response);
        }
        catch (Exception ex)
        {
            return await HttpManager.BadError<GetPlaylistItemDto>(ex);
        }
    }
}