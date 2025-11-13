using SoundBoard.BussinessObject.Dto.MusicLibrary;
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
    /// Logique d'interaction pour AddMusicLibrary.xaml
    /// </summary>
    public partial class AddMusicLibrary : UserControl
    {
        public event RoutedEventHandler CreateClicked;
        public event RoutedEventHandler CancelClicked;

        public AddMusicLibrariesDto? LibraryDto { get; set; } = new AddMusicLibrariesDto();

        public AddMusicLibrary()
        {
            InitializeComponent();
        }

        public void SetUserId(int userId)
        {
            LibraryDto.UserId = userId;
        }

        private void CreateButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LibraryDto.Name))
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
    }
}
