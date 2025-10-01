using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace SoundBoard.UI.WPF.Service
{
    public class RelayCommand : ICommand
    {
        private readonly Action<object> _execute;
        private readonly Predicate<object> _predicate;
        /// <summary>
        /// event handler
        /// </summary>
        public event EventHandler CanExecuteChanged
        {
            add { 
                CommandManager.RequerySuggested += value; }
            remove { 
                CommandManager.RequerySuggested -= value; 
            }
        }
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="execute"></param>
        /// <param name="predicate"></param>
        /// <exception cref="ArgumentNullException"></exception>
        public RelayCommand(Action<object> execute, Predicate<object> predicate)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _predicate = predicate;
        }
        /// <summary>
        /// predicate
        /// </summary>
        /// <param name="parameter"></param>
        /// <returns></returns>
        public bool CanExecute(object parameter) 
        {
            return CanExecute== null || CanExecute(parameter);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="parameter"></param>
        public void Execute(object parameter) 
        {
             _execute(parameter);
        }
        /// <summary>
        /// 
        /// </summary>
        public void RaiseCanExecuteChanged() 
        {
            CommandManager.InvalidateRequerySuggested();
        }
    }
}
