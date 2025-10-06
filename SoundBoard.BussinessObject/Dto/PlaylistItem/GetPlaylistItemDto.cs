using SoundBoard.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoundBoard.BussinessObject.Dto.PlaylistItem
{
    public class GetPlaylistItemDto:TGetDto
    {
        public int Id { get; set; }
        public int PlaylistId { get; set; }
        public int? MusicId { get; set; }
        public string? MusicName { get; set; }
        public int? SoundEffectId { get; set; }
        public string? SoundEffectName { get; set; } = string.Empty;
    }
}
