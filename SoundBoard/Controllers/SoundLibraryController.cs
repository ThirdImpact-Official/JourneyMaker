using Microsoft.AspNetCore.Mvc;
using SoundBoard.BussinessObject.Dto.SoundEffectLibrary;
using SoundBoard.Dto.SoundFile;
using SoundBoard.Repository.Interface;

namespace SoundBoard.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SoundLibraryController : GenericController<Models.SoundEffectLibrary,GetSoundEffectLibraryDto, AddSoundEffectLibraryDto, UpdateSoundEffectLibraryDto>
    {
        private readonly ISoundFileLibraryService _service;
        public SoundLibraryController(ISoundFileLibraryService service)
            : base((IBusinessService<Models.SoundEffectLibrary, GetSoundEffectLibraryDto, AddSoundEffectLibraryDto, UpdateSoundEffectLibraryDto>)service)
        {
            _service = service;
        }
    }
}
