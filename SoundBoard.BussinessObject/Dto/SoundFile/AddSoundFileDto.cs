using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SoundBoard.Dto.SoundFile
{
    public class AddSoundEffectDto : TAddDto
    {
        public string Name { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public int StartTime { get; set; } = 0;
        public int? EndTime { get; set; }
        public int SoundEffectLibraryId { get; set; }
        public List<string>? Tags { get; set; }
    }
}