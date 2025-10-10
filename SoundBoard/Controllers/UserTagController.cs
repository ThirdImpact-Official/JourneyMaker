using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SoundBoard.BussinessObject.DataType;
using SoundBoard.Dto.Tag;

namespace SoundBoard.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserTagController : GenericController<UserTag, GetUserTagDto, AddUserTagDto, UpdateUserTagDto>
{
    private readonly IUserTagService _service;

    public UserTagController(IUserTagService service)
        : base(service)
    {
        _service = service;
    }

    /// <summary>
    /// Récupère les tags d'un utilisateur spécifique
    /// </summary>
    [HttpGet("user/{userId}")]
    public async Task<ActionResult<PaginationResponse<GetUserTagDto>>> GetByUser(
        string userId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        try
        {
            var response = await _service.GetPageAsync(page, pageSize,
                t => t.UserId == userId);
            return HttpManager.HandleRequest(response);
        }
        catch (Exception ex)
        {
            return await HttpManager.BadPageError<GetUserTagDto>(ex);
        }
    }
}
