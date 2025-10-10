using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SoundBoard.BussinessObject.DataType;
using SoundBoard.Dto.MusicCycles;

namespace SoundBoard.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MusicCyclesController : GenericController<MusicCycles, GetMusicCycleDto, AddMusicCyclesDto, UpdateMusicCyclesDto>
{
    private readonly IMusicCycleService _service;

    public MusicCyclesController(IMusicCycleService service)
        : base(service)
    {
        _service = service;
    }

    /// <summary>
    /// Récupère les cycles d'un utilisateur spécifique
    /// </summary>
    [HttpGet("user/{userId}")]
    public async Task<ActionResult<PaginationResponse<GetMusicCycleDto>>> GetByUser(
        string userId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        try
        {
            var response = await _service.GetPageAsync(page, pageSize,
                mc => mc.UserId == userId);
            return HttpManager.HandleRequest(response);
        }
        catch (Exception ex)
        {
            return await HttpManager.BadPageError<GetMusicCycleDto>(ex);
        }
    }
}