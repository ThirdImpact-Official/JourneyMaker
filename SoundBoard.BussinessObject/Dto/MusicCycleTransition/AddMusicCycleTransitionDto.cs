using SoundBoard.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoundBoard.BussinessObject.Dto.MusicCycleTransition
{
    public class AddMusicCycleTransitionDto:TAddDto
    {
        public int NextCyclesId { get; set; }
        public int PreviousCyclesId { get; set; }
        public int Priority { get; set; }
        public string ConditionExpression { get; set; } = string.Empty;
    }
}
