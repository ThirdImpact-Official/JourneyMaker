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
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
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
        public ObservableCollection<SoundViewModel> Sounds { get; set; }
        public ObservableCollection<SoundItem> SoundUI { get; set; }
        public Soundgrid()
        {
            InitializeComponent();
            this.DataContext = this;   
            this.AllowDrop = true;
            this.Drop += Soundgrid_Drop;
            this.DragOver += Soundgrid_DragOver;
            if(Sounds == null)
                Sounds = new ObservableCollection<SoundViewModel>();

            if (SoundUI == null)
                SoundUI = new ObservableCollection<SoundItem>();
            CreatGrid();
        }
        /// <summary>
        /// Drag and drop
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Soundgrid_DragOver(object sender, System.Windows.DragEventArgs e)
        {
            if (e.Data.GetDataPresent(System.Windows.DataFormats.FileDrop))
            {
                e.Effects = System.Windows.DragDropEffects.Copy;
            }
            else
            {
                e.Effects &= System.Windows.DragDropEffects.None;
            }
            e.Handled = true;
        }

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
                                fileIndex++;
                            }
                            catch (Exception ex)
                            {
                                System.Windows.MessageBox.Show($"Erreur lors du chargement de {System.IO.Path.GetFileName(audioFiles[fileIndex])}: {ex.Message}",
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
        /// 
        /// </summary>
        /// <param name="filename"></param>
        /// <returns></returns>
        private bool IsAudioFile(string filename)
        {
            string[] SupportedExtension = { ".mp3", ".wav", ".wma", ".flac" };
            string Extension = System.IO.Path.GetExtension(filename);
            return SupportedExtension.Contains(Extension);
        }

        /// <summary>
        /// add a sound to the liste of the observableCollection
        /// </summary>
        /// <param name="SoundPath"></param>
        public void AddSound(string SoundPath)
        {
            SoundViewModel itemviewModel = new SoundViewModel(SoundPath);
            Sounds.Add(itemviewModel);
            SoundUI.Add(new SoundItem(itemviewModel));
            
        }
        /// <summary>
        /// Create the grid for 
        /// </summary>
        public void CreatGrid()
        {
            int i;
            for (i = 0; i < Maxrow; i++)
            {
                Maingrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            }
            for (i = 0; i < MaxCol; i++)
            {
                Maingrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            }

            // Ajouter les SoundItem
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
        /// retrieve the sound item stock at the index
        /// </summary>
        /// <param name="row"></param>
        /// <param name="col"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public SoundItem GetSound(int row, int col)
        {
            if (row < 0 || col < 0 || row > Maxrow || col > MaxCol)
                throw new ArgumentOutOfRangeException("position invalid");
                
            int index =row*MaxCol+col;
            return Maingrid.Children[index] as SoundItem;
        }
        /// <summary>
        /// Set a sound to a specific index 
        /// </summary>
        /// <param name="Rown"></param>
        /// <param name="Col"></param>
        /// <param name="filepath"></param>
        public void SetSound(int Rown, int Col, string filepath)
        {
            SoundItem item = GetSound(Rown, Col);
            item.SoundViewModel= new SoundViewModel(filepath);
        }
        /// <summary>
        ///  Clear a particular Sound
        /// </summary>
        /// <param name="row"></param>
        /// <param name="col"></param>
        public void ClearSound(int row, int col)
        {
            SoundItem item= GetSound(row, col);
            item.SoundViewModel = null;
        }
        public void ClearSound()
        {
            foreach (var item in Sounds)
            {
                Sounds.Remove(item);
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
