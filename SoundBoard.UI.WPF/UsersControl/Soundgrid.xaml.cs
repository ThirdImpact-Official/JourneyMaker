using SoundBoard.UI.WPF.ViewModel;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using UserControl = System.Windows.Controls.UserControl;

namespace SoundBoard.UI.WPF.UsersControl
{
    /// <summary>
    /// Logique d'interaction pour Soundgrid.xaml
    /// </summary>
    public partial class Soundgrid : UserControl
    {
        public int Maxrow = 4;
        public int MaxCol = 4;
        public string Names { get; set; } = Guid.NewGuid().ToString();

        public ObservableCollection<SoundViewModel> Sounds { get; set; }
        public ObservableCollection<SoundItem> SoundUI { get; set; }

        public Soundgrid()
        {
            InitializeComponent();

            this.DataContext = this;
            this.AllowDrop = true;
            this.Drop += Soundgrid_Drop;
            this.DragOver += Soundgrid_DragOver;

            if (Sounds == null)
                Sounds = new ObservableCollection<SoundViewModel>();

            if (SoundUI == null)
                SoundUI = new ObservableCollection<SoundItem>();

            CreatGrid();
        }

        /// <summary>
        /// Drag and drop
        /// </summary>
        private void Soundgrid_DragOver(object sender, System.Windows.DragEventArgs e)
        {
            if (e.Data.GetDataPresent(System.Windows.DataFormats.FileDrop))
            {
                e.Effects = System.Windows.DragDropEffects.Copy;
            }
            else
            {
                e.Effects = System.Windows.DragDropEffects.None;
            }
            e.Handled = true;
        }

        /// <summary>
        /// SoundGrid Drop property
        /// </summary>
        private void Soundgrid_Drop(object sender, System.Windows.DragEventArgs e)
        {
            if (e.Data.GetDataPresent(System.Windows.DataFormats.FileDrop))
            {
                string[] files = (string[])e.Data.GetData(System.Windows.DataFormats.FileDrop);

                // Filtrer les fichiers audio
                var audioFiles = files.Where(f => IsAudioFile(f)).ToList();

                if (audioFiles.Count == 0)
                {
                    System.Windows.MessageBox.Show("Aucun fichier audio valide détecté.", "Information",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                // Trouver la première case vide et remplir
                int fileIndex = 0;
                for (int row = 0; row < Maxrow && fileIndex < audioFiles.Count; row++)
                {
                    for (int col = 0; col < MaxCol && fileIndex < audioFiles.Count; col++)
                    {
                        var soundItem = GetSound(row, col);

                        // Si la case est vide (pas de ViewModel assigné)
                        if (soundItem.SoundViewModel == null)
                        {
                            try
                            {
                                soundItem.SoundViewModel = new SoundViewModel(audioFiles[fileIndex]);
                                Sounds.Add(soundItem.SoundViewModel);
                                fileIndex++;
                            }
                            catch (Exception ex)
                            {
                                System.Windows.MessageBox.Show($"Erreur lors du chargement de {Path.GetFileName(audioFiles[fileIndex])}: {ex.Message}",
                                              "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                                fileIndex++;
                            }
                        }
                    }
                }

                if (fileIndex < audioFiles.Count)
                {
                    System.Windows.MessageBox.Show($"{audioFiles.Count - fileIndex} fichier(s) n'ont pas pu être ajoutés (grille pleine).",
                                  "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        /// <summary>
        /// Vérifier si le fichier est un fichier audio
        /// </summary>
        private bool IsAudioFile(string filename)
        {
            string[] supportedExtension = { ".mp3", ".wav", ".wma", ".flac" };
            string extension = Path.GetExtension(filename).ToLowerInvariant();
            return supportedExtension.Contains(extension);
        }

        /// <summary>
        /// Ajouter un son à la collection
        /// </summary>
        public void AddSound(string soundPath)
        {
            SoundViewModel itemViewModel = new SoundViewModel(soundPath);
            Sounds.Add(itemViewModel);
            SoundUI.Add(new SoundItem(itemViewModel));
        }

        /// <summary>
        /// Créer la grille
        /// </summary>
        public void CreatGrid()
        {
            for (int i = 0; i < Maxrow; i++)
            {
                Maingrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            }
            for (int i = 0; i < MaxCol; i++)
            {
                Maingrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            }

           LoadEmpty();
        }

        /// <summary>
        /// Charger une grille vide
        /// </summary>
        public void LoadEmpty()
        {
            for (int row = 0; row < Maxrow; row++)
            {
                for (int col = 0; col < MaxCol; col++)
                {
                    var soundItem = new SoundItem();
                    Grid.SetRow(soundItem, row);
                    Grid.SetColumn(soundItem, col);
                    Maingrid.Children.Add(soundItem);
                }
            }
        }

        /// <summary>
        /// Récupérer le sound item à l'index
        /// </summary>
        public SoundItem GetSound(int row, int col)
        {
            if (row < 0 || col < 0 || row >= Maxrow || col >= MaxCol)
                throw new ArgumentOutOfRangeException("position invalid");

            int index = row * MaxCol + col;
            return Maingrid.Children[index] as SoundItem;
        }

        /// <summary>
        /// Définir un son à un index spécifique
        /// </summary>
        public void SetSound(int row, int col, string filepath)
        {
            SoundItem item = GetSound(row, col);
            item.SoundViewModel = new SoundViewModel(filepath);

            if (!Sounds.Contains(item.SoundViewModel))
            {
                Sounds.Add(item.SoundViewModel);
            }
        }

        /// <summary>
        /// Effacer un son particulier
        /// </summary>
        public void ClearSound(int row, int col)
        {
            SoundItem item = GetSound(row, col);

            if (item.SoundViewModel != null)
            {
                Sounds.Remove(item.SoundViewModel);
                item.SoundViewModel = null;
            }
        }

        /// <summary>
        /// Effacer tous les sons de la grille
        /// </summary>
        public void ClearAllSounds()
        {
            for (int row = 0; row < Maxrow; row++)
            {
                for (int col = 0; col < MaxCol; col++)
                {
                    var soundItem = GetSound(row, col);
                    if (soundItem != null)
                    {
                        soundItem.SoundViewModel = null;
                    }
                }
            }
            Sounds.Clear();
        }

        private void Grid_ScrollChanged(object sender, ScrollChangedEventArgs e)
        {
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
        }
    }
}