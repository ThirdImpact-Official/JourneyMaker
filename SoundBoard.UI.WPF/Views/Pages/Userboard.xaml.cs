using CommunityToolkit.Mvvm.Input;
using Microsoft.VisualBasic.Devices;
using SoundBoard.UI.WPF.ViewModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using MessageBox = System.Windows.MessageBox;
using SoundBoard.UI.WPF.UsersControl;

namespace SoundBoard.UI.WPF.Views.Pages
{
    /// <summary>
    /// Logique d'interaction pour Userboard.xaml
    /// </summary>
    public partial class Userboard : Page
    {
        public ObservableCollection<SoundViewModel> Sounds { get; set; }
        public ICommand AddSoundCommand { get; }
        public ICommand RemoveCommand { get; }
        public PageGrid pageGrid { get; }
        public Userboard()
        {
            DataContext = this;
            this.AllowDrop = true;
           

            InitializeComponent();

            Sounds = new ObservableCollection<SoundViewModel>();
            pageGrid = new PageGrid();
            gridUserboard.Children.Add(pageGrid);
            AddSoundCommand = new RelayCommand(
                AddSound
                );
            RemoveCommand = new RelayCommand(ClearAll,() => Sounds.Count > 0
            );
        }

      
        /// <summary>
        /// Drop Down application
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Userboard_Drop(object sender, System.Windows.DragEventArgs e)
        {
            if (e.Data.GetDataPresent(System.Windows.DataFormats.FileDrop))
            {
                string[] files = (string[])e.Data.GetData(System.Windows.DataFormats.FileDrop);

                foreach (string file in files)
                {
                    if (IsAudioFile(file))
                    {
                        try
                        {
                            var soundViewModel = new SoundViewModel(file); 
                           
                            Sounds.Add(soundViewModel);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Error loading {System.IO.Path.GetFileName(file)}: {ex.Message}",
                                          "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
            }
        }
        /// <summary>
        /// Cleanup when window closes
        /// </summary>
        private void Userboard_Unloaded(object sender, RoutedEventArgs e)
        {
            foreach (var sound in Sounds)
            {
                Sounds.Remove(sound);
            }
        }
        /// <summary>
        /// /
        /// </summary>
        /// <param name="filename"></param>
        /// <returns></returns>
        public bool IsAudioFile(string filename)
        {
            string[] SupportedExtension = {".mp3",".wav",".wma",".flac" };
            string Extension = System.IO.Path.GetExtension(filename);
            return SupportedExtension.Contains(Extension);
        }
        public void AddSound()
        {
            var openfile = new OpenFileDialog
            {
                Filter = "Audio Files|*.mp3;*.wav;*.wma;*.aac;*.flac;*.ogg;*.m4a|All Files|*.*",
                Multiselect = true,
                Title = "Select Audio Files"
            };

            if (openfile.ShowDialog() == DialogResult.OK)
            {
                foreach (var filePath in openfile.FileNames) 
                {
                    try
                    {
                        var soundViewmodel = new SoundViewModel(filePath);
                        Sounds.Add(soundViewmodel);
                    }
                    catch (Exception ex) 
                    {
                        MessageBox.Show($"Error loading {filePath}: {ex.Message}",
                                   "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }
        private void Soundgrid_Loaded(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want To Confirm", "Confirm to clear ", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                foreach (var sound in Sounds)
                {
                    Sounds.Remove(sound);
                }
                Sounds.Clear();
            }
        }
        private void ClearAll()
        {
            var result = MessageBox.Show("Are you sure you want To Confirm", "Confirm to clear ", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                foreach (var sound in Sounds)
                {
                    Sounds.Remove(sound);
                }
                Sounds.Clear();
            }
        }


    }
}
