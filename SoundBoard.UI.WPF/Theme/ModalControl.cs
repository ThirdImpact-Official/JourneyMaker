using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Brush = System.Windows.Media.Brush;

namespace SoundBoard.UI.WPF.Theme;

public partial class ModalControl : UserControl
{
    static ModalControl()
    {
       
        DefaultStyleKeyProperty.OverrideMetadata(typeof(ModalControl),
            new FrameworkPropertyMetadata(typeof(ModalControl)));
    }

    #region Dependency Properties

    // Commands
    public static readonly DependencyProperty OkCommandProperty =
        DependencyProperty.Register(nameof(OkCommand), typeof(ICommand), typeof(ModalControl));

    public static readonly DependencyProperty CancelCommandProperty =
        DependencyProperty.Register(nameof(CancelCommand), typeof(ICommand), typeof(ModalControl));

    public static readonly DependencyProperty OverlayClickCommandProperty =
        DependencyProperty.Register(nameof(OverlayClickCommand), typeof(ICommand), typeof(ModalControl));

    // Visibility and Text
    public static readonly DependencyProperty ShowCancelButtonProperty =
        DependencyProperty.Register(nameof(ShowCancelButton), typeof(bool), typeof(ModalControl),
            new PropertyMetadata(true));

    public static readonly DependencyProperty HeaderProperty =
        DependencyProperty.Register(nameof(Header), typeof(string), typeof(ModalControl));

    public static readonly DependencyProperty OkButtonTextProperty =
        DependencyProperty.Register(nameof(OkButtonText), typeof(string), typeof(ModalControl),
            new PropertyMetadata("OK"));

    public static readonly DependencyProperty CancelButtonTextProperty =
        DependencyProperty.Register(nameof(CancelButtonText), typeof(string), typeof(ModalControl),
            new PropertyMetadata("Cancel"));

    // Styling
    public static readonly DependencyProperty ModalWidthProperty =
        DependencyProperty.Register(nameof(ModalWidth), typeof(double), typeof(ModalControl),
            new PropertyMetadata(400.0));

    public static readonly DependencyProperty MaxModalWidthProperty =
        DependencyProperty.Register(nameof(MaxModalWidth), typeof(double), typeof(ModalControl),
            new PropertyMetadata(600.0));

    public static readonly DependencyProperty ModalBackgroundProperty =
        DependencyProperty.Register(nameof(ModalBackground), typeof(Brush), typeof(ModalControl),
            new PropertyMetadata(System.Windows.Media.Brushes.White));

    public static readonly DependencyProperty OverlayBackgroundProperty =
        DependencyProperty.Register(nameof(OverlayBackground), typeof(Brush), typeof(ModalControl),
            new PropertyMetadata(new SolidColorBrush(Color.FromArgb(0x80, 0, 0, 0))));

    public static readonly DependencyProperty OverlayOpacityProperty =
        DependencyProperty.Register(nameof(OverlayOpacity), typeof(double), typeof(ModalControl),
            new PropertyMetadata(1.0));

    public static readonly DependencyProperty CornerRadiusProperty =
        DependencyProperty.Register(nameof(CornerRadius), typeof(CornerRadius), typeof(ModalControl),
            new PropertyMetadata(new CornerRadius(12)));

    public static readonly DependencyProperty HeaderFontSizeProperty =
        DependencyProperty.Register(nameof(HeaderFontSize), typeof(double), typeof(ModalControl),
            new PropertyMetadata(16.0));

    #endregion

    #region Properties

    public ICommand OkCommand
    {
        get => (ICommand)GetValue(OkCommandProperty);
        set => SetValue(OkCommandProperty, value);
    }

    public ICommand CancelCommand
    {
        get => (ICommand)GetValue(CancelCommandProperty);
        set => SetValue(CancelCommandProperty, value);
    }

    public ICommand OverlayClickCommand
    {
        get => (ICommand)GetValue(OverlayClickCommandProperty);
        set => SetValue(OverlayClickCommandProperty, value);
    }

    public bool ShowCancelButton
    {
        get => (bool)GetValue(ShowCancelButtonProperty);
        set => SetValue(ShowCancelButtonProperty, value);
    }

    public string Header
    {
        get => (string)GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    public string OkButtonText
    {
        get => (string)GetValue(OkButtonTextProperty);
        set => SetValue(OkButtonTextProperty, value);
    }

    public string CancelButtonText
    {
        get => (string)GetValue(CancelButtonTextProperty);
        set => SetValue(CancelButtonTextProperty, value);
    }

    public double ModalWidth
    {
        get => (double)GetValue(ModalWidthProperty);
        set => SetValue(ModalWidthProperty, value);
    }

    public double MaxModalWidth
    {
        get => (double)GetValue(MaxModalWidthProperty);
        set => SetValue(MaxModalWidthProperty, value);
    }

    public Brush ModalBackground
    {
        get => (Brush)GetValue(ModalBackgroundProperty);
        set => SetValue(ModalBackgroundProperty, value);
    }

    public Brush OverlayBackground
    {
        get => (Brush)GetValue(OverlayBackgroundProperty);
        set => SetValue(OverlayBackgroundProperty, value);
    }

    public double OverlayOpacity
    {
        get => (double)GetValue(OverlayOpacityProperty);
        set => SetValue(OverlayOpacityProperty, value);
    }

    public CornerRadius CornerRadius
    {
        get => (CornerRadius)GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    public double HeaderFontSize
    {
        get => (double)GetValue(HeaderFontSizeProperty);
        set => SetValue(HeaderFontSizeProperty, value);
    }

    #endregion
}