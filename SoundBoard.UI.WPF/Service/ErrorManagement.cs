using SoundBoard.UI.WPF.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SoundBoard.UI.WPF.Service
{
    public static class ErrorManagement
    {
        public static void ErrorBox(Exception ex)
        {
            switch (ex)
            {
                case ArgumentNullException:
                    MessageBox.Show(ex.Message);
                    break;
                case ArgumentException:
                    MessageBox.Show(ex.Message);
                    break;
                case NullReferenceException:
                    MessageBox.Show(ex.Message);
                    break;
                case HttpIOException:
                    MessageBox.Show(ex.Message);
                    break;
                case IOException:
                    MessageBox.Show(ex.Message);
                    break;
                case Exception:
                    MessageBox.Show(ex.Message);
                    break;
                default:
                    break;
            }
        }

        public static void ErrorBox(string message, EError error)
        {
            switch (error)
            {
                case EError.Unknown:
                    MessageBox.Show(message);
                    break;
                case EError.None:
                    MessageBox.Show(message);
                    break;
                default:
                    MessageBox.Show(message);
                    break;
            }
        }
        public static void ErrorBox(string message)
        {
            MessageBox.Show(message);
        }
    }
}
