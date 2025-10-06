using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SoundBoard.Dto.MusicItem
{
    public class UpdateMusicCycleItemDto : TUpdateDto
    {
        public int MusicId { get; set; }
        public int Position { get; set; }
    }
}