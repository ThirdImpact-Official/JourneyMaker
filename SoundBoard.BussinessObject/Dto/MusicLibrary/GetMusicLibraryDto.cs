using SoundBoard.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoundBoard.BussinessObject.Dto.MusicLibrary
{
    public class GetMusicLibrariesDto : TGetDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int UserId { get; set; }
        public List<GetMusicFileDto>? Musics { get; set; }
    }
}
