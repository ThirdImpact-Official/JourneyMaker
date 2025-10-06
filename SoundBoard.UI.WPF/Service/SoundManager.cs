using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using NAudio.Wave;
using SoundBoard.UI.WPF.ViewModel;

namespace SoundBoard.UI.WPF.Service
{
    public class SoundManager: IDisposable
    {
        private readonly WaveOutEvent outputDevice = new WaveOutEvent();
        private  AudioFileReader audioFileReader = new AudioFileReader("");

        private List<SoundViewModel> SoundPlaylist = new List<SoundViewModel>();
        private SoundViewModel CurrentSoundView { get; set; }
        private int CurrentSoundIndex = -1;
        private bool isDisposed=false;

        /// <summary>
        /// 
        /// </summary>
        public SoundManager()
        {
            outputDevice = new WaveOutEvent();
            outputDevice.PlaybackStopped += OnPlaybackStopped;

            PlaySoundCommand = new RelayCommand(
                execute: (parameter) => PlaySound(CurrentSoundView),
                canExecute:(parameter) => SoundPlaylist.Count > 0 && !IsPlaying
            );

            StopCommand = new RelayCommand(
                execute: _ => StopSound(),
                canExecute: _ => IsPlaying
            );

            RewindCommand = new RelayCommand(
                execute: (param) => RewindSound(),
                canExecute: (param) => IsPlaying
            );

            StartPlaylistCommand = new RelayCommand(
                execute: (param) => Start(),
                canExecute: (param) => SoundPlaylist.Count > 0 && !IsPlaying
            );

            PauseCommand = new RelayCommand(
                execute: (param) => PauseSound(),
                canExecute: (param) => IsPlaying
            );

            VolumeDownCommand = new RelayCommand(
                execute: (param) => VolumesDown(),
                canExecute: (param) => Volume > 0f
            );

            VolumeUpCommand = new RelayCommand(
                execute: (param) => VolumesUp(),
                canExecute: (param) =>  Volume < 1f
            );
        }
        #region COMMAND
        public ICommand PlaySoundCommand { get; }
        public ICommand StopCommand { get; }
        public ICommand PauseCommand { get; }
        public ICommand RewindCommand { get; }
        public ICommand StartPlaylistCommand { get; }
        public ICommand VolumeDownCommand { get; }
        public ICommand VolumeUpCommand { get; }
        #endregion

        public bool isPlaying;

        public bool isInitialized;
        public string Title;
        public float Volume {
            get => outputDevice?.Volume ?? 0f;
            set
            {
                if (outputDevice != null)
                {
                    outputDevice.Volume = Math.Clamp(value, 0.0f, 1.0f);
                    UpdateCommandStates();
                }
            }
        }
        
        public string SoundUri { get; }

        public bool IsPlaying
        {
            get { return isPlaying; }
            set { isPlaying = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public void Start()
        {
            try
            {
                foreach (var itemSound in SoundPlaylist)
                {
                        CurrentSoundView= itemSound;
                        PlaySound(CurrentSoundView); 
                }
            }
            catch (System.Exception ex)
            {

                ErrorManagement.ErrorBox(ex);
            }
            finally
            {
                UpdateCommandStates();
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="soundViewModel"></param>
        public void AddPlaylist(SoundViewModel soundViewModel)
        {
            try
            {
                if (soundViewModel != null)
                {
                    SoundPlaylist.Add(soundViewModel);
                    UpdateCommandStates();
                }
            }
            catch (System.Exception ex)
            {
                ErrorManagement.ErrorBox(ex);
            }
            finally
            {
                UpdateCommandStates();
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="soundViewModel"></param>
        public void RemoveFromPlaylist(SoundViewModel soundViewModel)
        {
            try
            {
                SoundPlaylist.Remove(soundViewModel);
                UpdateCommandStates();
            }
            catch (System.Exception ex) {
                ErrorManagement.ErrorBox(ex);
            }
            finally
            {
                UpdateCommandStates();
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="soundViewModel"></param>
        public void PlaySound(SoundViewModel soundViewModel)
        {
            try
            {
                if (soundViewModel == null)
                {
                    ErrorManagement.ErrorBox("There is no sound",Models.EError.Forbbiden);
                    return; 
                }
                audioFileReader = new AudioFileReader(soundViewModel.FileName);
                outputDevice.Init(audioFileReader);

                if (audioFileReader.Length > 0) {
                    RewindSound();
                }
                IsPlaying = true;
                outputDevice?.Play();

            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error Playing Sound " + ex.ToString());
                ErrorManagement.ErrorBox(ex);
            }
            finally
            {
                UpdateCommandStates();
            }
        }
        /// <summary>
        /// Stop a sound during the play
        /// </summary>
        public void StopSound()
        {
            try
            {
                if (outputDevice != null)
                {
                    outputDevice?.Stop();
                    IsPlaying = false;
                    UpdateCommandStates(); 
                }

            }
            catch (System.Exception ex) { 
                ErrorManagement.ErrorBox(ex);
            }
            finally
            {
                UpdateCommandStates();
            }
        }
        /// <summary>
        /// permet de mettre un son sur pause
        /// </summary>
        public void PauseSound()
        {
            try
            {
                if (outputDevice != null)
                {
                    outputDevice?.Pause();
                    IsPlaying = false;
                    UpdateCommandStates();
                }
            }
           
            catch (System.Exception ex) { 
                ErrorManagement.ErrorBox(ex);
            }
            finally
            {
                UpdateCommandStates();
            }
        }
        /// <summary>
        /// permet de rembobiner un son 
        /// </summary>
        public void RewindSound()
        {
            try
            {
                if (outputDevice != null)
                {
                    audioFileReader.Position = 0;
                }
            }
            catch (System.Exception ex) {
                ErrorManagement.ErrorBox(ex);
            }
            finally
            {
                UpdateCommandStates();
            }
        }
        /// <summary>
        /// allow the user to decrease the volumes of the sound manager s
        /// </summary>
        public void VolumesDown()
        {
            try
            {
                if (outputDevice != null)
                { 
                    outputDevice.Volume =Math.Max(0f,Volume - 0.1f);
                }
            }
            catch (System.Exception ex) {
                ErrorManagement.ErrorBox(ex);
            }
            finally
            {
                UpdateCommandStates();
            }
        }
        /// <summary>
        /// Allow a user to decrease the volumes of the sound manager
        /// 
        /// </summary>
        public void VolumesUp()
        {
            try
            {
                if (outputDevice != null)
                {
                    outputDevice.Volume = Math.Min(1f, Volume + 0.1f);
                }
            }
            catch (System.Exception ex) {
                ErrorManagement.ErrorBox(ex);
            }
             finally
            {
                UpdateCommandStates();
            }
        }

        /// <summary>
        /// Dipose of the Component inside  The Soundmanager
        /// </summary>
        public void Dispose()
        {
            try
            {
                if (outputDevice != null)
                {
                    outputDevice?.Dispose();
                    audioFileReader?.Dispose();
                    
                }
            }
            catch (Exception ex) {
                ErrorManagement.ErrorBox(ex);
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnPlaybackStopped(object sender, StoppedEventArgs e)
        {
            IsPlaying = false;

            // Rewind to start when playback finishes
            if (audioFileReader != null && audioFileReader.Position >= audioFileReader.Length)
            {
                audioFileReader.Position = 0;
            }
        }
        /// <summary>
        /// notify in case of a update 
        /// </summary>
        private void UpdateCommandStates()
        {
            // Notify all commands to refresh their CanExecute status
            (PlaySoundCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (StopCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (PauseCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (RewindCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (StartPlaylistCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (VolumeUpCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (VolumeDownCommand as RelayCommand)?.RaiseCanExecuteChanged();
        }


    }
}