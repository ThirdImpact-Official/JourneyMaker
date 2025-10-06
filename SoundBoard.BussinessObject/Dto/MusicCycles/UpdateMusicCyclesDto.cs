using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SoundBoard.Dto.MusicCycles
{
    public class UpdateMusicCyclesDto : TUpdateDto
    {
        public string Name { get; set; } = string.Empty;
        public bool AutoPlay { get; set; }
    }
}