using SoundBoard.BussinessObject.Dto.MusicCycleTransition;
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
    /// Logique d'interaction pour AddTransition.xaml
    /// </summary>
    public partial class AddTransition : System.Windows.Controls.UserControl
    {
        public event RoutedEventHandler CreateClicked;
        public event RoutedEventHandler CancelClicked;

        public AddMusicCycleTransitionDto? TransitionDto { get; set; } = new AddMusicCycleTransitionDto();

        // Sample data for cycles (you would load this from your service)
        public List<GetMusicCycleDto>? AvailableCycles { get; set; } = new List<GetMusicCycleDto>();

        public AddTransition()
        {
            InitializeComponent();
            LoadAvailableCycles();
            TransitionDto.Priority = 5; // Default priority
        }

        private void LoadAvailableCycles()
        {
            // This should be replaced with actual data from your service
            AvailableCycles = new List<GetMusicCycleDto>
            {
                new GetMusicCycleDto { Id = 1, Name = "Main Theme" },
                new GetMusicCycleDto { Id = 2, Name = "Battle Music" },
                new GetMusicCycleDto { Id = 3, Name = "Exploration" },
                new GetMusicCycleDto{ Id = 4, Name = "Boss Fight" },
                new GetMusicCycleDto { Id = 5, Name = "Calm Ambient" },
                new GetMusicCycleDto{ Id = 6, Name = "Suspense" }
            };

            // Maintenant les ComboBox ont des noms et peuvent être référencées
            PreviousCycleComboBox.ItemsSource = AvailableCycles;
            NextCycleComboBox.ItemsSource = AvailableCycles;
        }

        public void SetAvailableCycles(List<GetMusicCycleDto> cycles)
        {
            AvailableCycles = cycles ?? new List<GetMusicCycleDto>();
            // Maintenant les ComboBox ont des noms et peuvent être référencées
            PreviousCycleComboBox.ItemsSource = AvailableCycles;
            NextCycleComboBox.ItemsSource = AvailableCycles;
        }

        private void CreateButton_Click(object sender, RoutedEventArgs e)
        {
            // Validation
            if (TransitionDto.PreviousCyclesId <= 0)
            {
                System.Windows.MessageBox.Show("Please select a 'From' cycle.", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (TransitionDto.NextCyclesId <= 0)
            {
                System.Windows.MessageBox.Show("Please select a 'To' cycle.", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (TransitionDto.PreviousCyclesId == TransitionDto.NextCyclesId)
            {
                System.Windows.MessageBox.Show("Cannot create transition to the same cycle.", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (TransitionDto.Priority < 1 || TransitionDto.Priority > 10)
            {
                System.Windows.MessageBox.Show("Priority must be between 1 and 10.", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            CreateClicked?.Invoke(this, new RoutedEventArgs());
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            CancelClicked?.Invoke(this, new RoutedEventArgs());
        }

        private void TimeConditionButton_Click(object sender, RoutedEventArgs e)
        {
            TransitionDto.ConditionExpression = "Time > 10:00 && Day == \"Monday\"";
        }

        private void RandomConditionButton_Click(object sender, RoutedEventArgs e)
        {
            TransitionDto.ConditionExpression = "Random() < 0.3";
        }

        private void ClearConditionButton_Click(object sender, RoutedEventArgs e)
        {
            TransitionDto.ConditionExpression = string.Empty;
        }

        // Helper method to get cycle names for display
        public string GetPreviousCycleName()
        {
            return AvailableCycles.FirstOrDefault(c => c.Id == TransitionDto.PreviousCyclesId)?.Name ?? "Unknown";
        }

        public string GetNextCycleName()
        {
            return AvailableCycles.FirstOrDefault(c => c.Id == TransitionDto.NextCyclesId)?.Name ?? "Unknown";
        }
    }

}

