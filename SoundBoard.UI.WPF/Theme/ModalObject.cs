using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace SoundBoard.UI.WPF.Theme
{
    public class ModalObject : ContentControl
    {
        public static readonly DependencyProperty IsOpenProperty =
            DependencyProperty.Register(nameof(IsOpen), typeof(bool), typeof(ModalObject),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public static readonly DependencyProperty DialogResultProperty =
            DependencyProperty.Register(nameof(DialogResult), typeof(bool?), typeof(ModalObject),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public static readonly DependencyProperty TitleProperty =
            DependencyProperty.Register(nameof(Title), typeof(string), typeof(ModalObject),
                new PropertyMetadata("Dialog"));

        static ModalObject()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ModalObject),
                new FrameworkPropertyMetadata(typeof(ModalObject)));
        }

        public bool IsOpen
        {
            get => (bool)GetValue(IsOpenProperty);
            set => SetValue(IsOpenProperty, value);
        }

        public bool? DialogResult
        {
            get => (bool?)GetValue(DialogResultProperty);
            set => SetValue(DialogResultProperty, value);
        }

        public string Title
        {
            get => (string)GetValue(TitleProperty);
            set => SetValue(TitleProperty, value);
        }

        // Commands pour les boutons standards
        public ICommand OkCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand CloseCommand { get; }

        public ModalObject()
        {
            OkCommand = new RelayCommand(ExecuteOk, CanExecuteOk);
            CancelCommand = new RelayCommand(ExecuteCancel);
            CloseCommand = new RelayCommand(ExecuteClose);
        }

        private void ExecuteOk()
        {
            DialogResult = true;
            IsOpen = false;
        }

        private void ExecuteCancel()
        {
            DialogResult = false;
            IsOpen = false;
        }

        private void ExecuteClose()
        {
            DialogResult = null;
            IsOpen = false;
        }

        private bool CanExecuteOk() => true; // Peut être surchargé
    }
}
