using SoundBoard.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoundBoard.BussinessObject.Dto.SessionGame
{
    public class UpdateSessionGameDto:TUpdateDto
    {
        public string Name { get; set; } = string.Empty;
    }
}
