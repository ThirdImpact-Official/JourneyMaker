using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoundBoard.UI.WPF.Models
{
    /// <summary>
    /// Represent the type of error 
    /// We Could Encounter during the project 
    /// </summary>
    public enum EError
    {
        None = 0,
        Unknown = 1,
        UnAuthorised=2,
        OutOfBound=3,
        ArgumentBad=4,
        Forbbiden=5,
        HttpError=6,
        Good=7
    }
}
