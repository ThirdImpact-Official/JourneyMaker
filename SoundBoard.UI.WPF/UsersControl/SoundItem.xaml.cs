using SoundBoard.UI.WPF.Service;
using SoundBoard.UI.WPF.UsersControl.Component;
using SoundBoard.UI.WPF.ViewModel;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SoundBoard.UI.WPF.UsersControl
{
    /// <summary>
    /// Interaction logic for SoundItem.xaml
    /// </summary>
    public partial class SoundItem : System.Windows.Controls.UserControl, INotifyPropertyChanged
    {
        #region Dependency Properties

        public static readonly DependencyProperty SoundViewModelProperty =
            DependencyProperty.Register(
                nameof(SoundViewModel),
                typeof(SoundViewModel),
                typeof(SoundItem),
                new PropertyMetadata(null, OnSoundViewModelChanged));

        public static readonly DependencyProperty CardnameProperty =
            DependencyProperty.Register(
                nameof(Cardname),
                typeof(string),
                typeof(SoundItem),
                new PropertyMetadata("Empty", OnCardnameChanged));

        #endregion

        #region Private Fields

        private static SoundManager _soundManager = new SoundManager();
        private bool _isPlaying;

        #endregion

        #region Public Properties

        /// <summary>
        /// Gets or sets the sound view model
        /// </summary>
        public SoundViewModel SoundViewModel
        {
            get => (SoundViewModel)GetValue(SoundViewModelProperty);
            set => SetValue(SoundViewModelProperty, value);
        }

        /// <summary>
        /// Gets or sets the card display name
        /// </summary>
        public string Cardname
        {
            get => (string)GetValue(CardnameProperty);
            set => SetValue(CardnameProperty, value);
        }

        /// <summary>
        /// Gets the sound manager instance
        /// </summary>
        public static SoundManager SoundManager
        {
            get {

                if (_soundManager == null)
                {
                    _soundManager = new SoundManager();

                
                }
                return _soundManager;
            }
        }

        /// <summary>
        /// Gets or sets whether the sound is currently playing
        /// </summary>
        public bool IsPlaying
        {
            get => _isPlaying;
            set
            {
                if (_isPlaying != value)
                {
                    _isPlaying = value;
                    UpdatePlayButtonState();
                    OnPropertyChanged();
                }
            }
        }

        #endregion

        #region Events

        public event PropertyChangedEventHandler? PropertyChanged;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of SoundItem with a view model
        /// </summary>
        public SoundItem(SoundViewModel itemViewModel)
        {
            InitializeComponent();
            InitializeSoundItem(itemViewModel);
        }

        /// <summary>
        /// Default constructor
        /// </summary>
        public SoundItem()
        {
            InitializeComponent();
            InitializeSoundItem(null);
        }

        #endregion

        #region Private Methods

        private void InitializeSoundItem(SoundViewModel viewModel)
        {
            DataContext = this;
          
            if (viewModel != null)
            {
                SoundViewModel = viewModel;
                Cardname = System.IO.Path.GetFileNameWithoutExtension(viewModel.FileName);
            }
            else
            {
                Cardname = "Empty";
            }
        }

        private static void OnSoundViewModelChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var soundItem = (SoundItem)d;

            if (e.NewValue is SoundViewModel newViewModel)
            {
                soundItem.Cardname = System.IO.Path.GetFileNameWithoutExtension(newViewModel.FileName);
            }
        }

        private static void OnCardnameChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var soundItem = (SoundItem)d;
            soundItem.UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            // Update any visual elements if needed
        }

        private void UpdatePlayButtonState()
        {
            if (PlayPauseIcon != null && PlayPauseText != null)
            {
                if (IsPlaying)
                {
               
                    PlayPauseText.Text = "Pause";
                    PlayButton.Background = new SolidColorBrush(System.Windows.Media.Color.FromRgb(220, 20, 60)); // Crimson for pause
                }
                else
                {
                  
                    PlayPauseText.Text = "Play";
                    PlayButton.Background = new SolidColorBrush(System.Windows.Media.Color.FromRgb(65, 105, 225)); // Royal blue for play
                }
            }
        }

        #endregion

        #region Event Handlers

        /// <summary>
        /// Handles the play/pause button click event
        /// </summary>
        private void PlayButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (SoundViewModel?.FileName == null)
                {
                    System.Windows.MessageBox.Show("No sound file selected.", "Playback Error",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (IsPlaying)
                {
                    SoundManager.PauseSound();
                    IsPlaying = false;
                }
                else
                {
                    SoundManager.PlaySound(SoundViewModel);
                    IsPlaying = true;
                }
            }
            catch (Exception ex)
            {
                ErrorManagement.ErrorBox(ex);
                IsPlaying = false;
            }
        }

        /// <summary>
        /// Handles the stop button click event
        /// </summary>
        private void StopButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                SoundManager.StopSound();
                IsPlaying = false;
            }
            catch (Exception ex)
            {
                ErrorManagement.ErrorBox(ex);
            }
        }

        /// <summary>
        /// Handles the volume button click event
        /// </summary>
        private void VolumeButton_Click(object sender, RoutedEventArgs e)
        {
            // Implement volume control logic here
            System.Windows.MessageBox.Show("Volume control dialog would open here.", "Volume Control",
                MessageBoxButton.OK, MessageBoxImage.Information);
            var volumeModal = new VolumesSoundItem()
            {
                
                VolumeLevel = SoundViewModel.Volume,
                OkCommand = new RelayCommand(() =>
                {
                    // Apply volume changes
                    this.DialogResult = false;
                }),
                CancelCommand = new RelayCommand(() =>
                {
                    this.DialogResult = false;
                })
            };

        }

        #endregion

        #region INotifyPropertyChanged Implementation

        /// <summary>
        /// Raises the PropertyChanged event
        /// </summary>
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion
    }
}