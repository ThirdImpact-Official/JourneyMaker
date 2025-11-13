using SoundBoard.BussinessObject.Dto.MusicLibrary;
using SoundBoard.Dto.Auth;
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

namespace SoundBoard.UI.WPF.UsersControl.Forms
{
    /// <summary>
    /// Logique d'interaction pour LoginForm.xaml
    /// </summary>
    public partial class LoginForm : System.Windows.Controls.UserControl
    {
        public event RoutedEventHandler CreateClicked;
        public event RoutedEventHandler CancelClicked;
        public LoginRequestDto LibraryDto { get; set; } = new LoginRequestDto();
        public LoginForm()
        {
            InitializeComponent();
        }
        private void CreateButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LibraryDto.Email))
            {
                MessageBox.Show("Please enter a library name.", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            CreateClicked?.Invoke(this, new RoutedEventArgs());
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            CancelClicked?.Invoke(this, new RoutedEventArgs());
        }

        private void LibraryPasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            // Mettre à jour le DTO avec le mot de passe
            LibraryDto.Password = PasswordText.Password;
        }
    }
}

