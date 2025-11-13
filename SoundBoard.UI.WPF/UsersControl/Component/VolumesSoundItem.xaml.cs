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

namespace SoundBoard.UI.WPF.UsersControl.Component
{
    /// <summary>
    /// Logique d'interaction pour VolumesSoundItem.xaml
    /// </summary>
    public partial class VolumesSoundItem : UserControl
    {
        public static readonly DependencyProperty VolumesLevelProperty =
            DependencyProperty.Register(
                "VolumeLevel", 
                typeof(double), 
                typeof(VolumesSoundItem),
                new PropertyMetadata(0.5)); 

        public static readonly DependencyProperty IsMutedProperty =
             DependencyProperty.Register(
                "IsMuted",
                typeof(bool),
                typeof(VolumesSoundItem),
                new PropertyMetadata(false));

        public static readonly DependencyProperty OkCommandProperty =
             DependencyProperty.Register(
                "IsMuted",
                typeof(bool),
                typeof(VolumesSoundItem),
                new PropertyMetadata(false));

        public static readonly DependencyProperty CancelCommandProperty =
             DependencyProperty.Register(
                "IsMuted",
                typeof(bool),
                typeof(VolumesSoundItem),
                new PropertyMetadata(false));

        public VolumesSoundItem()
        {
            InitializeComponent();
        }
        public double VolumeLevel
        {
            get => (Double)GetValue(VolumesLevelProperty);
            set => SetValue(VolumesLevelProperty, value);
        }
        public bool IsMuted
        {
            get => (bool)GetValue(IsMutedProperty);
            set => SetValue(IsMutedProperty, value);
        }

        public ICommand OkCommand
        { 
            get => (ICommand) GetValue(OkCommandProperty);
            set => SetValue(OkCommandProperty, value);
        }
        public ICommand CancelCommand
        {
            get => (ICommand)GetValue(CancelCommandProperty);
            set => SetValue(CancelCommandProperty, value);
        }
    }
}
