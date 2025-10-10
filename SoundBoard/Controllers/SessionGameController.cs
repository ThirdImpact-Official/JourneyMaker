using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SoundBoard.BussinessObject.DataType;
using SoundBoard.BussinessObject.Dto.SessionGame;

namespace SoundBoard.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SessionGameController : GenericController<SessionGame, GetSessionGameDto, AddSessionGameDto, UpdateSessionGameDto>
    {
        private readonly ISessionGameService _service;

        public SessionGameController(ISessionGameService service)
            : base(service)
        {
            _service = service;
        }

        /// <summary>
        /// Récupère les sessions d'un utilisateur spécifique
        /// </summary>
        [HttpGet("user/{userId}")]
        public async Task<ActionResult<PaginationResponse<GetSessionGameDto>>> GetByUser(
            string userId,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            try
            {
                var response = await _service.GetPageAsync(page, pageSize,
                    sg => sg.UserId == userId);
                return HttpManager.HandleRequest(response);
            }
            catch (Exception ex)
            {
                return await HttpManager.BadPageError<GetSessionGameDto>(ex);
            }
        }
    }
}
