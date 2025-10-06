using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SoundBoard.Dto.MusicCycles
{
    public class GetMusicCycleItemDto : TGetDto
    {
        public int Id { get; set; }
        public int MusicCycleId { get; set; }
        public int MusicId { get; set; }
        public string? MusicTitle { get; set; }
        public int Position { get; set; }
    }
}
