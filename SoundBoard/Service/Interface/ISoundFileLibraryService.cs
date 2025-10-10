using SoundBoard.BussinessObject.Dto.SoundEffectLibrary;

namespace SoundBoard.Service.Interface
{
    public interface ISoundFileLibraryService : IBusinessService<Models.SoundEffectLibrary, GetSoundEffectLibraryDto, AddSoundEffectLibraryDto, UpdateSoundEffectLibraryDto>
    {
    }
}
