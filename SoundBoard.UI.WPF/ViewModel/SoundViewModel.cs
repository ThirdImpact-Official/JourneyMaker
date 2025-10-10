using Microsoft.Xaml.Behaviors.Media;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;
using SoundBoard.UI.WPF.Service;
using SoundBoard.UI.WPF.UsersControl;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace SoundBoard.UI.WPF.ViewModel
{
    public class SoundViewModel : INotifyPropertyChanged
    {
        private int id;
        private string name = string.Empty;
        private string fileName = string.Empty;
        private int startTime;
        private int? endTime;
        private int soundEffectLibraryId;

        public event PropertyChangedEventHandler PropertyChanged;

        // Propriétés du modèle API
        public int Id
        {
            get => id;
            set
            {
                if (id != value)
                {
                    id = value;
                    OnPropertyChanged(nameof(Id));
                }
            }
        }

        public string Name
        {
            get => name;
            set
            {
                if (name != value)
                {
                    name = value;
                    OnPropertyChanged(nameof(Name));
                }
            }
        }

        public string FileName
        {
            get => fileName;
            set
            {
                if (fileName != value)
                {
                    fileName = value;
                    OnPropertyChanged(nameof(FileName));
                }
            }
        }

        public int StartTime
        {
            get => startTime;
            set
            {
                if (startTime != value)
                {
                    startTime = value;
                    OnPropertyChanged(nameof(StartTime));
                }
            }
        }

        public int? EndTime
        {
            get => endTime;
            set
            {
                if (endTime != value)
                {
                    endTime = value;
                    OnPropertyChanged(nameof(EndTime));
                }
            }
        }

        public int SoundEffectLibraryId
        {
            get => soundEffectLibraryId;
            set
            {
                if (soundEffectLibraryId != value)
                {
                    soundEffectLibraryId = value;
                    OnPropertyChanged(nameof(SoundEffectLibraryId));
                }
            }
        }

        public ObservableCollection<string> Tags { get; set; }

        // Propriété calculée pour la durée
        public int? Duration => EndTime.HasValue ? EndTime.Value - StartTime : null;

        // Commandes
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }

        /// <summary>
        /// Constructor
        /// </summary>
        public SoundViewModel(string fileName)
        {
            Tags = new ObservableCollection<string>();

            EditCommand = new RelayCommand(
                execute: (param) => EditSound(),
                canExecute: (param) => Id > 0
            );

            DeleteCommand = new RelayCommand(
                execute: _ => DeleteSound(),
                canExecute: _ => Id > 0
            );
        }
        public SoundViewModel()
        {
            
        }
        /// <summary>
        /// Constructor avec initialisation
        /// </summary>
        public SoundViewModel(int id, string name, string fileName, int startTime, int? endTime, int soundEffectLibraryId) : this()
        {
            Id = id;
            Name = name;
            FileName = fileName;
            StartTime = startTime;
            EndTime = endTime;
            SoundEffectLibraryId = soundEffectLibraryId;
        }

        private void EditSound()
        {
            // TODO: Implémenter la logique d'édition
        }

        private void DeleteSound()
        {
            // TODO: Implémenter la logique de suppression
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
