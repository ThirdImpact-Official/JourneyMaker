using SoundBoard.Dto.MusicCycles;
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
    /// Logique d'interaction pour AddMusicCycle.xaml
    /// </summary>
    public partial class AddMusicCycle : System.Windows.Controls.UserControl
    {
        public event RoutedEventHandler CreateClicked;
        public event RoutedEventHandler CancelClicked;

        public AddMusicCyclesDto CycleDto { get; set; } = new AddMusicCyclesDto();

        // Additional properties for cycle settings
        public string Description { get; set; } = string.Empty;
        public int LoopCount { get; set; }
        public int FadeDuration { get; set; }

        public AddMusicCycle()
        {
            InitializeComponent();
            // Set default values
            CycleDto.AutoPlay = true; // Default to auto-play
        }

        public void SetUserId(int userId)
        {
            CycleDto.UserId = userId;
        }

        private void CreateButton_Click(object sender, RoutedEventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(CycleDto.Name))
            {
                System.Windows.MessageBox.Show("Please enter a cycle name.", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (CycleDto.UserId <= 0)
            {
                System.Windows.MessageBox.Show("Invalid user ID.", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Get additional settings
            LoopCount = GetSelectedLoopCount();
            FadeDuration = GetSelectedFadeDuration();

            CreateClicked?.Invoke(this, new RoutedEventArgs());
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            CancelClicked?.Invoke(this, new RoutedEventArgs());
        }

        private int GetSelectedLoopCount()
        {
            if (LoopCountComboBox.SelectedItem is ComboBoxItem item && item.Tag is string tag)
            {
                return int.TryParse(tag, out int result) ? result : 0;
            }
            return 0; // Infinite
        }

        private int GetSelectedFadeDuration()
        {
            if (FadeDurationComboBox.SelectedItem is ComboBoxItem item && item.Tag is string tag)
            {
                return int.TryParse(tag, out int result) ? result : 0;
            }
            return 0; // No fade
        }

        // Method to get all cycle settings
        public CycleSettings GetCycleSettings()
        {
            return new CycleSettings
            {
                LoopCount = LoopCount,
                FadeDuration = FadeDuration,
                Description = Description
            };
        }
    }

    // Additional class to hold cycle settings
    public class CycleSettings
    {
        public int LoopCount { get; set; }
        public int FadeDuration { get; set; }
        public string Description { get; set; } = string.Empty;

        public bool IsInfiniteLoop => LoopCount == 0;
        public bool HasFade => FadeDuration > 0;
    }
}

