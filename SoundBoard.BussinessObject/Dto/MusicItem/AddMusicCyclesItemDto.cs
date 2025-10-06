using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SoundBoard.Dto.MusicItem
{
    public class AddMusicCyclesItemDto : TAddDto
    {
        public int MusicCycleId { get; set; }
        public int MusicId { get; set; }
        public int Position { get; set; }
    }
}