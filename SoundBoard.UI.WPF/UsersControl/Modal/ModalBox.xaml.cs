using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace SoundBoard.UI.WPF.UsersControl
{
    /// <summary>
    /// Logique d'interaction pour ModalBox.xaml
    /// </summary>
    public partial class ModalBox : Window
    {
        public string InputText { get; set; }
        public ModalBox()
        {
            InitializeComponent();
            this.WindowStartupLocation = WindowStartupLocation.CenterOwner;
        }
        public ModalBox(string title,string message): this()
        {
           this.Title = title;
           this.MessageText.Text = message;
        }

        public string GetInput()
        {
            return InputText;
        }
        private void okButton_Click(object sender, RoutedEventArgs e)
        {
            InputText = gridName.Text;
            DialogResult = true;
            this.Close();
        }
        private void cancelButton_click(object sender, RoutedEventArgs e)
        { 
            DialogResult = false;
            this.Close();
        }
        public void Button_Click(object sender, EventArgs e)
        {
            InputText = gridName.Text;
          
        }
        /// <summary>
        /// Méthode statique pour afficher la modal facilement
        /// </summary>
        public static string ShowDialog(string title, string message, string defaultValue = "")
        {
            var modal = new ModalBox(title, message);
            modal.gridName.Text = defaultValue;
            modal.gridName.SelectAll();
            modal.gridName.Focus();

            bool? result = modal.ShowDialog();

            return result == true ? modal.InputText : null;
        }
    }
}
