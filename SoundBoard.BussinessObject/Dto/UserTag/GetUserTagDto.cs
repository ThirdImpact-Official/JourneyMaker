using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SoundBoard.Dto.Tag
{
    /// <summary>
    /// Dto for get user tag
    /// </summary>
    public class GetUserTagDto : TGetDto
    {
        
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Color { get; set; }
        public int UserId { get; set; }
    }
}
