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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SoundBoard.UI.WPF.UsersControl.Modal
{
    /// <summary>
    /// Logique d'interaction pour ModalBoxWrapper.xaml
    /// </summary>
    public partial class ModalBoxWrapper : Window
    {
        public static readonly DependencyProperty TitleTextProperty =
            DependencyProperty.Register(
                "TitleText",
                typeof(string),
                typeof(ModalBoxWrapper),
                new PropertyMetadata("Modal Title"));

        public string TitleText
        {
            get => (string)GetValue(TitleTextProperty); set => SetValue(TitleTextProperty, value);
        }

        /// <summary>
        /// constructor
        /// </summary>
        public ModalBoxWrapper()
        {
            InitializeComponent();
            DataContext = null;
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        // Optional: Handle escape key to close
        protected override void OnKeyDown(System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Escape)
            {
                DialogResult = false;
                Close();
            }
            base.OnKeyDown(e);
        }
    }
}
