using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SoundBoard.Dto.MusicItem;

namespace SoundBoard.Dto.MusicCycles
{
    public class AddMusicCyclesDto : TAddDto
    {
        public string Name { get; set; } = string.Empty;
        public bool AutoPlay { get; set; }
        public int UserId { get; set; }
    }
}