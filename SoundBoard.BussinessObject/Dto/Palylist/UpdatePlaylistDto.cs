using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SoundBoard.Dto.Palylist
{
    public class UpdatePlaylistDto : TUpdateDto
    {
        public string Name { get; set; } = string.Empty;
    }
}