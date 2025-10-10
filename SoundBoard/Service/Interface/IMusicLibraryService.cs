using SoundBoard.BussinessObject.Dto.MusicLibrary;

namespace SoundBoard.Service.Interface;

public interface IMusicLibraryService: 
    IBusinessService<MusicLibrairies,
        GetMusicLibrariesDto,
        AddMusicLibrariesDto,
        UpdateMusicLibrariesDto>
{

}
