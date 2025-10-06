using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SoundBoard.Dto.User;

namespace SoundBoard.Dto.Tag
{
    /// <summary>
    /// Dto for update user tag
    /// </summary>
    public class UpdateUserTagDto : TUpdateDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Color { get; set; }
    }
}

