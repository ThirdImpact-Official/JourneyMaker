using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SoundBoard.Models.Favorite
{
    public class FavoriteSoundEffect : BaseEntity
    {
        public int SoundEffectId { get; set; }
        public SoundEffect? SoundEffect { get; set; }
        public string UserId { get; set; } = string.Empty;
        public User? User { get; set; }
    }
}
