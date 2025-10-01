using Microsoft.Xaml.Behaviors.Media;
using SoundBoard.UI.WPF.Service;
using SoundBoard.UI.WPF.UsersControl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;
using System.ComponentModel;

namespace SoundBoard.UI.WPF.ViewModel
{
    public class SoundViewModel : INotifyPropertyChanged
    {
        public WaveOutEvent? outputDevice;
        public AudioFileReader audioFile;


        public event PropertyChangedEventHandler PropertyChanged;

        public ICommand? PlaySoundCommand { get; }
        public ICommand StopCommand { get; }
        
        public ICommand RewindCommand { get; }

        public ICommand VolumeCommand { get;  }
        public bool isPlaying;

        public bool isInitialized;
        public string Title;
        public int maxVolumes;
        
        public string SoundUri { get; }

        public bool IsPlaying
        {
            get => this.isPlaying;
            private set
            {
                if (isPlaying != value)
                {
                    isPlaying = value;
                    OnPropertyChanged(nameof(IsPlaying));
                }
            }
        }


        /// <summary>
        /// Constructor
        /// </summary>
        public SoundViewModel(string soundUri)
        {

            if (string.IsNullOrEmpty(soundUri))
            {
                throw new ArgumentNullException(nameof(soundUri));
            }

            SoundUri = soundUri;
            outputDevice = new WaveOutEvent();
            audioFile = new AudioFileReader(SoundUri);
            Title = System.IO.Path.GetFileName(soundUri);
            outputDevice.Init(audioFile);

            PlaySoundCommand = new RelayCommand(
                execute: _=> PlaySound() ,
                predicate: (param) => !string.IsNullOrEmpty(param as string)
                );

            StopCommand = new RelayCommand(
                execute: _ => StopSound(),
                predicate: _ => IsPlaying
                );

            RewindCommand = new RelayCommand(
                execute:_ => RewindSound() ,
                predicate: _ => isInitialized
                );

           
            isInitialized = true;
        }

        ~SoundViewModel()
        {
        }

        public void PlaySound()
        {
            try
            {
                if (!isInitialized)
                {
                    outputDevice = new WaveOutEvent();
                    audioFile = new AudioFileReader(SoundUri);
                    outputDevice.Init(audioFile);
                }
                if (audioFile.Length > 0) {
                    RewindSound();
                }
                IsPlaying = true;
                outputDevice?.Play();
                
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error Playing Sound " + ex.ToString());
            }
           
        }
        public void StopSound()
        {
            outputDevice?.Stop();
            IsPlaying = false;
        }
        public void RewindSound()
        {
            audioFile.Position = 0;
        }
        public void VolumesDown()
        {
            outputDevice.Volume--;
        }
        public void VolumesUP()
        {
            outputDevice.Volume++;
        }
        public void Dispose()
        {
            outputDevice?.Dispose();
        }
        private void OnPlaybackStopped(object sender, StoppedEventArgs e)
        {
            IsPlaying = false;

            // Rewind to start when playback finishes
            if (audioFile != null && audioFile.Position >= audioFile.Length)
            {
                audioFile.Position = 0;
            }
        }
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
