using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SoundBoard.BussinessObject.Dto.MusicLibrary;
using SoundBoard.Models;

namespace SoundBoard.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MusicLibraryController : GenericController<MusicLibrairies, GetMusicLibrariesDto, AddMusicLibrariesDto, UpdateMusicLibrariesDto>
    {
        private readonly IMusicLibraryService _musicLibraryService;
        public MusicLibraryController(IMusicLibraryService musicService) : base(musicService)
        {
            _musicLibraryService = musicService;
        }
    }
}
