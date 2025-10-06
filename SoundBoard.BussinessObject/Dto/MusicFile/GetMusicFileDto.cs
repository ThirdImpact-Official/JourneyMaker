using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SoundBoard.Dto.MusicFile
{
    public class GetMusicFileDto : TGetDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public float Volumes { get; set; }
        public int Duration { get; set; }
        public int? StartTime { get; set; }
        public int? EndTime { get; set; }
        public int MusicLibrairiesId { get; set; }
        public List<string>? Tags { get; set; }
    }
}