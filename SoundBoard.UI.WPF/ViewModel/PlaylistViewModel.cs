using SoundBoard.Dto.Palylist;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace SoundBoard.UI.WPF.ViewModel;



    // Separate ViewModel class
    public class PlaylistViewModel : INotifyPropertyChanged
    {
        private AddPlaylistDto _playlistDto = new AddPlaylistDto();

        public AddPlaylistDto PlaylistDto
        {
            get => _playlistDto;
            set
            {
                _playlistDto = value;
                OnPropertyChanged();
            }
        }

        public ICommand CreatePlaylistCommand { get; }
        public ICommand CancelCommand { get; }

        public PlaylistViewModel(int userId)
        {
            PlaylistDto.UserId = userId;

            CreatePlaylistCommand = new RelayCommand(
                execute: CreatePlaylist,
                canExecute: () => !string.IsNullOrWhiteSpace(PlaylistDto?.Name)
            );

            CancelCommand = new RelayCommand(ExecuteCancel);
        }

        private void CreatePlaylist()
        {
            if (!string.IsNullOrWhiteSpace(PlaylistDto.Name))
            {
                // Call service to create playlist
                // _playlistService.CreatePlaylist(PlaylistDto);

                // Reset
                PlaylistDto = new AddPlaylistDto { UserId = PlaylistDto.UserId };
                OnPropertyChanged(nameof(PlaylistDto));
            }
        }

        private void ExecuteCancel()
        {
            // Reset or close
            PlaylistDto = new AddPlaylistDto { UserId = PlaylistDto.UserId };
            OnPropertyChanged(nameof(PlaylistDto));
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }


