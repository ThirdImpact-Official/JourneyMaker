using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace SoundBoard.UI.WPF.Service
{
    public class PlaySoundCommand : RelayCommand
    {
       public PlaySoundCommand(Action<object> execute, Predicate<object> canExecute = null) : base(execute, canExecute)
       { }
    }
}
