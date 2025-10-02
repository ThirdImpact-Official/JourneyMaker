using SoundBoard.UI.WPF.Service;
using SoundBoard.UI.WPF.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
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
    /// Logique d'interaction pour SoundItem.xaml
    /// </summary>
    public partial class SoundItem : UserControl, INotifyPropertyChanged
    {
        public static readonly DependencyProperty SoundViewModelProperty =
        DependencyProperty.Register(
        nameof(SoundViewModel),
        typeof(SoundViewModel),
        typeof(SoundItem),
        new PropertyMetadata(null));

        public string _cardname;

        public event PropertyChangedEventHandler? PropertyChanged;
        /// <summary>
        /// 
        /// </summary>
        public string Cardname {
            get => this._cardname; 
            
            set { 
                this._cardname = value;
                this.cardTitle.Content = value;
                OnPropertyChanged(nameof(Cardname));
            }
        }
        /// <summary>
        /// View Model
        /// </summary>
        public SoundViewModel SoundViewModel
        {
            get => (SoundViewModel)GetValue(SoundViewModelProperty);
            set{ SetValue(SoundViewModelProperty, value);
                if (value?.audioFile?.FileName != null)
                    Cardname = System.IO.Path.GetFileName(value.audioFile.FileName);
                else
                    Cardname = "Empty";

            }
        }

        public SoundItem(SoundViewModel itemviewModel)
        {
            InitializeComponent();
            SoundViewModel = itemviewModel; // utiliser l'objet passé
            Cardname = System.IO.Path.GetFileName(SoundViewModel.audioFile.FileName);
            this.DataContext = this;
        }

        public SoundItem()
        {
            InitializeComponent();
            this.DataContext = this;
            Cardname = "Empty";
            this.cardTitle.Content = Cardname;
        }
        public SoundItem(SoundViewModel soundViewModel, Wpf.Ui.Controls.Button soundButton, bool contentLoaded) : this(soundViewModel)
        {
          
            _contentLoaded = contentLoaded;
            this.cardTitle.Content = SoundViewModel.Title; 
            this.DataContext = this;
        }
        /// <summary>
        /// implement the event link to the play button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CardAction_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (SoundViewModel.SoundUri != null)
                {
                    this.cardTitle.Content =  SoundViewModel.Title;
                    SoundViewModel.PlaySound();

                }
                else
                {
                   SoundViewModel.StopSound();
                }
              
                
            }
            catch (Exception ex) {
              ErrorManagement.ErrorBox(ex);
            }
        }
        /// <summary>
        /// implement the event link to the stop event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void StopButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {

          
                this.cardTitle.Content = SoundViewModel.Title;
                SoundViewModel.StopSound();
                SoundViewModel.RewindSound();
            }
            catch (Exception ex) {
                ErrorManagement.ErrorBox(ex);
            }
        }
        /// <summary>
        /// allow th property management
        /// </summary>
        /// <param name="propertyName"></param>
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
