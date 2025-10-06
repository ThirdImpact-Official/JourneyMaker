using SoundBoard.BussinessObject.Dto.PlaylistItem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SoundBoard.Dto.Palylist
{
    public class GetPlaylistDto : TGetDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int UserId { get; set; }
        public List<GetPlaylistItemDto>? Items { get; set; }
    }
}