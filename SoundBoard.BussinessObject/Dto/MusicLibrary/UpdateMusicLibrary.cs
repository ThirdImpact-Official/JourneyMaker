using SoundBoard.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoundBoard.BussinessObject.Dto.MusicLibrary
{
    public class UpdateMusicLibrariesDto: TUpdateDto
    {
        public string Name { get; set; } = string.Empty;
    }
}
