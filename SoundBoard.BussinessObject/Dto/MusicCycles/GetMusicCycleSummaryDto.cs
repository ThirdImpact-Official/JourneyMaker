using SoundBoard.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoundBoard.BussinessObject.Dto.MusicCycles
{
    public class GetMusicCycleSummaryDto : TGetDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool AutoPlay { get; set; }
        public int UserId { get; set; }
        public int ItemsCount { get; set; }
    }
}
