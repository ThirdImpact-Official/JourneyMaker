using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SoundBoard.Dto.MusicTag
{
    public class AddMusicTagDto : TAddDto
    {
        public int MusicId { get; set; }
        public int TagId { get; set; }
    }
}