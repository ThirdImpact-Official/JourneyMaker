using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SoundBoard.BussinessObject.DataType;
using SoundBoard.BussinessObject.Dto.MusicCycleTransition;
using SoundBoard.Dto.MusicCycles;
using SoundBoard.Dto.MusicItem;

namespace SoundBoard.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MusicCycleTransitionController : ControllerBase
    {
        private readonly IMusicCycleService _service;

        public MusicCycleTransitionController(IMusicCycleService  service)
        {
            _service = service;
        }

        /// <summary>
        /// Récupère les transitions depuis un cycle spécifique
        /// </summary>
        [HttpGet("from/{cycleId}")]
        public async Task<ActionResult<PaginationResponse<GetMusicCycleTransitionDto>>> GetTransitionsFrom(
            int cycleId,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            try
            {
                var response = await _service.GetNextTransitionbyIdAsync(page, pageSize,cycleId);
                return HttpManager.HandleRequest(response);
            }
            catch (Exception ex)
            {
                return await HttpManager.BadPageError<GetMusicCycleTransitionDto>(ex);
            }
        }

        /// <summary>
        /// Récupère les transitions vers un cycle spécifique
        /// </summary>
        [HttpGet("to/{cycleId}")]
        public async Task<ActionResult<PaginationResponse<GetMusicCycleTransitionDto>>> GetTransitionsTo(
            int cycleId,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            try
            {
                PaginationResponse<GetMusicCycleTransitionDto> response = await _service.GetPreviousTransitionbyIdAsync(page, pageSize,cycleId);
                return HttpManager.HandleRequest(response);
            }
            catch (Exception ex)
            {
                return await HttpManager.BadPageError<GetMusicCycleTransitionDto>(ex);
            }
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
        public async Task<ActionResult<ServiceResponse<GetMusicCycleTransitionDto>>> AddMusicCycleItemByIdAsync([FromBody] AddMusicCycleTransitionDto payload)
        {
            try
            {
                ServiceResponse<GetMusicCycleTransitionDto> response = await _service.AddMusicCycleTransition(payload);
                return HttpManager.HandleRequest(response);
            }
            catch (Exception ex)
            {

                return await HttpManager.BadError<GetMusicCycleTransitionDto>(ex);
            }
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<ServiceResponse<GetMusicCycleTransitionDto>>> UpdateMusicCycleItemByIdAsync(int id, [FromBody] UpdateMusicCycleTransitionDto payload)
        {
            try
            {
                ServiceResponse<GetMusicCycleTransitionDto> response = await _service.UpdateMusicCycleTransitionAsync(id, payload);
                return HttpManager.HandleRequest(response);
            }
            catch (Exception ex)
            {
                return await HttpManager.BadError<GetMusicCycleTransitionDto>(ex);
            }
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<ServiceResponse<GetMusicCycleTransitionDto>>> DeleteMusicCycleItemByIdAsync(int id)
        {
            try
            {
                ServiceResponse<GetMusicCycleTransitionDto> response = await _service.DeleteMusicCycleTransitionByIdAsync(id);
                return HttpManager.HandleRequest(response);
            }
            catch (Exception ex)
            {
                return await HttpManager.BadError<GetMusicCycleTransitionDto>(ex);
            }
        }
    }
}
