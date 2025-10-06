using SoundBoard.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoundBoard.BussinessObject.Dto.PlaylistItem
{
    internal class AddPlaylistItem: TAddDto
    {
        public int PlaylistId { get; set; }
        public int? MusicId { get; set; }
        public int? SoundEffectId { get; set; }
    }
}
