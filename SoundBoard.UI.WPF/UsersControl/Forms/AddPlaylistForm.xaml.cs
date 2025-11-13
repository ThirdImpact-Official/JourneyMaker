using SoundBoard.Dto.Palylist;
using System;
using System.Windows;
using System.Windows.Controls;
using CommunityToolkit.Mvvm.Input;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace SoundBoard.UI.WPF.UsersControl.Forms
{
    /// <summary>
    /// Logique d'interaction pour AddPlaylistForm.xaml
    /// </summary>
    public partial class AddPlaylistForm : System.Windows.Controls.UserControl
    {
        public event RoutedEventHandler CreateClicked;
        public event RoutedEventHandler CancelClicked;

        public string PlaylistName => PlaylistNameTextBox.Text;
        public string Description => DescriptionTextBox.Text;

        public AddPlaylistForm()
        {
            InitializeComponent();
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(PlaylistName))
            {
                System.Windows.MessageBox.Show("Please enter a playlist name.", "Validation Error",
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