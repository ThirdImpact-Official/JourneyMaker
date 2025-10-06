using Microsoft.AspNetCore.Mvc;
using SoundBoard.Dto.SoundFile;
using SoundBoard.Repository.Interface;

namespace SoundBoard.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SoundLibraryController : GenericController<Models.SoundEffectLibrary,GetSoundEffectDto,AddSoundEffectDto,UpdateSoundEffectDto>
    {
        private readonly ISoundFileService _service;
        public SoundLibraryController(ISoundFileService service) : base((IBusinessService<SoundEffectLibrary, GetSoundEffectDto, AddSoundEffectDto, UpdateSoundEffectDto>)service)
        {
            _service = service;
        }
    }
}
