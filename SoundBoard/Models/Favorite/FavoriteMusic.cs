using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SoundBoard.Models.Favorite
{
    public class FavoriteMusic : BaseEntity
    {
        public int MusicId { get; set; }
        public Music? Music { get; set; }
        public string UserId { get; set; } = string.Empty;
        public User? User { get; set; }
    }
}
