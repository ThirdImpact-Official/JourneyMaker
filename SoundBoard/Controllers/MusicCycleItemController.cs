using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SoundBoard.BussinessObject.DataType;
using SoundBoard.Dto.MusicCycles;
using SoundBoard.Dto.MusicItem;

namespace SoundBoard.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MusicCycleItemController : ControllerBase
{
    private readonly IMusicCycleService _service;

    public MusicCycleItemController( IMusicCycleService service) 
    {
        _service = service;
    }
    /// <summary>
    /// get music by id 
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<ServiceResponse<GetMusicCycleItemDto>>> GetMusicCycleByIdAsync(int id)
    {
        try
        {
            ServiceResponse<GetMusicCycleItemDto> response = await _service.GetMusicCycleItemAsync(id);
            return HttpManager.HandleRequest(response);
        }
        catch (Exception ex)
        {
            return await HttpManager.BadError<GetMusicCycleItemDto>(ex);
        }
    }
    /// <summary>
    /// Récupère les items d'un cycle spécifique
    /// </summary>
    [HttpGet("cycle/{cycleId}")]
    public async Task<ActionResult<PaginationResponse<GetMusicCycleItemDto>>> GetByCycle(
        int cycleId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        try
        {
            var response = await _service.GetAllMusicCycleItemByIdAsync(cycleId, page, pageSize);
            return HttpManager.HandleRequest(response);
        }
        catch (Exception ex)
        {
            return await HttpManager.BadPageError<GetMusicCycleItemDto>(ex);
        }
    }
    [HttpPost]
    public async Task<ActionResult<ServiceResponse<GetMusicCycleItemDto>>> AddMusicCycleItemByIdAsync([FromBody] AddMusicCyclesItemDto payload)
    {
        try
        {
            ServiceResponse<GetMusicCycleItemDto> response = await _service.AddMusicCycleItemAsync(payload);
            return HttpManager.HandleRequest(response);
        }
        catch (Exception ex)
        {

            return await HttpManager.BadError<GetMusicCycleItemDto>(ex);
        }
    }
    [HttpPut("{id}")]
    public async Task<ActionResult<ServiceResponse<GetMusicCycleItemDto>>> UpdateMusicCycleItemByIdAsync(int id,[FromBody] UpdateMusicCycleItemDto payload)
    {
        try
        {
            ServiceResponse<GetMusicCycleItemDto> response = await _service.UpdateMusicCycleItemAsync(id,payload);
            return HttpManager.HandleRequest(response);
        }
        catch (Exception ex)
        {
            return await HttpManager.BadError<GetMusicCycleItemDto>(ex);
        }
    }
    [HttpDelete("{id}")]
    public async Task<ActionResult<ServiceResponse<GetMusicCycleItemDto>>> DeleteMusicCycleItemByIdAsync( int id)
    {
        try
        {
            ServiceResponse<GetMusicCycleItemDto> response = await _service.DeleteMusicCycleItemByIdAsync(id);
            return HttpManager.HandleRequest(response);
        }
        catch (Exception ex)
        {
            return await HttpManager.BadError<GetMusicCycleItemDto>(ex);
        }
    }
}