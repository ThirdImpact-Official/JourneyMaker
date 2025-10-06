using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SoundBoard.Dto.MusicTag
{
    public class GetMusicTagDto : TGetDto
    {
        public int MusicId { get; set; }
        public int TagId { get; set; }
        public string TagName { get; set; } = string.Empty;
        public string? TagColor { get; set; }
    }
}