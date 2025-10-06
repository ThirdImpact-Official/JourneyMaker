using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SoundBoard.Dto.Tag
{
    /// <summary>
    /// Dto for add user tag
    /// </summary>
    public class AddUserTagDto : TAddDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Color { get; set; }
        public int UserId { get; set; }
    }
}

