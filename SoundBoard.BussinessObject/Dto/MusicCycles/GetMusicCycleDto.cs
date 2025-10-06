using SoundBoard.BussinessObject.Dto.MusicCycleTransition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SoundBoard.Dto.MusicCycles
{
    public class GetMusicCycleDto : TGetDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool AutoPlay { get; set; }
        public int UserId { get; set; }
        public List<GetMusicCycleItemDto>? Items { get; set; }
        public List<GetMusicCycleTransitionDto>? TransitionsFrom { get; set; }
        public List<GetMusicCycleTransitionDto>? TransitionsTo { get; set; }
    }
}
