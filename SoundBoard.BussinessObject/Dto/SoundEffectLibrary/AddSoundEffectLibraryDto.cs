using SoundBoard.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoundBoard.BussinessObject.Dto.SoundEffectLibrary
{
    public class AddSoundEffectLibraryDto: TAddDto
    {
        public string Name { get; set; } = string.Empty;
        public int UserId { get; set; }
    }
}
