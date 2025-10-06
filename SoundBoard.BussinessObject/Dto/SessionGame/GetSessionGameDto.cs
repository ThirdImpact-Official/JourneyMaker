using SoundBoard.BussinessObject.Dto.MusicCycles;
using SoundBoard.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoundBoard.BussinessObject.Dto.SessionGame
{
    public class GetSessionGameDto :TGetDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int UserId { get; set; }
        public List<GetMusicCycleSummaryDto>? Cycles { get; set; }
    }
}
