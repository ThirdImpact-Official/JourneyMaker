using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoundBoard.UI.WPF.Service
{
    public static class ModalService
    {

        /// <summary>
        /// SHOW DIALOG 
        /// </summary>
        /// <param name="userControl"></param>
        /// <param name="onClose"></param>
        public static void ShowDialog(this UserControl userControl, Action onClose = null)
        {
            if (onClose != null)
            {
                userControl.ShowDialog(onClose);
            }

        }

        /// <summary>
        /// CLOSE DIALOG
        /// </summary>
        /// <param name="userControl"></param>
        public static void CloseDialog(this UserControl userControl)
        {
            userControl.CloseDialog();
        }
    }
}
