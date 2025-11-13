using SoundBoard.Dto.Tag;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;

namespace SoundBoard.UI.WPF.UsersControl.Forms
{
    public partial class AddTag : UserControl
    {
        public event RoutedEventHandler CreateClicked;
        public event RoutedEventHandler CancelClicked;

        public AddUserTagDto TagDto { get; set; } = new AddUserTagDto();

        // Default colors for quick selection
        private readonly string[] _defaultColors = {
            "#FF4444", "#4444FF", "#44FF44", "#FFFF44",
            "#FF44FF", "#FF8844", "#44FFFF", "#FF88CC"
        };

        public AddTag()
        {
            InitializeComponent();
            // Set default color
            TagDto.Color = _defaultColors[1]; // Blue as default
            UpdateColorSelection();
        }

        public void SetUserId(int userId)
        {
            TagDto.UserId = userId;
        }

        private void CreateButton_Click(object sender, RoutedEventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(TagDto.Name))
            {
                MessageBox.Show("Please enter a tag name.", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(TagDto.Color))
            {
                MessageBox.Show("Please select a color for the tag.", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (TagDto.UserId <= 0)
            {
                MessageBox.Show("Invalid user ID.", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            CreateClicked?.Invoke(this, new RoutedEventArgs());
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            CancelClicked?.Invoke(this, new RoutedEventArgs());
        }

        private void ColorButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is string colorHex)
            {
                TagDto.Color = colorHex;
                UpdateColorSelection();
            }
        }

        private void CustomColorButton_Click(object sender, RoutedEventArgs e)
        {
            var colorDialog = new System.Windows.Forms.ColorDialog();
            colorDialog.AnyColor = true;
            colorDialog.FullOpen = true;

            // Convert current color to System.Drawing.Color
            if (!string.IsNullOrEmpty(TagDto.Color))
            {
                try
                {
                    // CORRECTION : Utiliser ColorConverter correctement
                    var currentColor = (Color)ColorConverter.ConvertFromString(TagDto.Color);
                    colorDialog.Color = System.Drawing.Color.FromArgb(currentColor.A, currentColor.R, currentColor.G, currentColor.B);
                }
                catch (Exception ex)
                {
                    // Si la conversion échoue, utiliser une couleur par défaut
                    System.Diagnostics.Debug.WriteLine($"Color conversion error: {ex.Message}");
                }
            }

            if (colorDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                var selectedColor = colorDialog.Color;
                TagDto.Color = $"#{selectedColor.R:X2}{selectedColor.G:X2}{selectedColor.B:X2}";
                UpdateColorSelection();
            }
        }

        private void UpdateColorSelection()
        {
            // Reset all color buttons
            RedColorButton.Style = (Style)FindResource("ColorButton");
            BlueColorButton.Style = (Style)FindResource("ColorButton");
            GreenColorButton.Style = (Style)FindResource("ColorButton");
            YellowColorButton.Style = (Style)FindResource("ColorButton");
            PurpleColorButton.Style = (Style)FindResource("ColorButton");
            OrangeColorButton.Style = (Style)FindResource("ColorButton");
            TealColorButton.Style = (Style)FindResource("ColorButton");
            PinkColorButton.Style = (Style)FindResource("ColorButton");

            // Highlight selected color
            if (!string.IsNullOrEmpty(TagDto.Color))
            {
                var selectedButton = FindColorButton(TagDto.Color);
                if (selectedButton != null)
                {
                    selectedButton.Style = (Style)FindResource("SelectedColorButton");
                }
            }
        }

        private Button FindColorButton(string colorHex)
        {
            return colorHex switch
            {
                "#FF4444" => RedColorButton,
                "#4444FF" => BlueColorButton,
                "#44FF44" => GreenColorButton,
                "#FFFF44" => YellowColorButton,
                "#FF44FF" => PurpleColorButton,
                "#FF8844" => OrangeColorButton,
                "#44FFFF" => TealColorButton,
                "#FF88CC" => PinkColorButton,
                _ => null
            };
        }

        // Helper method to get contrast color for text (white or black)
        public static Color GetContrastColor(string hexColor)
        {
            if (string.IsNullOrEmpty(hexColor)) return Colors.Black;

            try
            {
                // CORRECTION : Utiliser ColorConverter correctement
                var color = (Color)ColorConverter.ConvertFromString(hexColor);

                // Calculate relative luminance
                double luminance = (0.299 * color.R + 0.587 * color.G + 0.114 * color.B) / 255;

                return luminance > 0.5 ? Colors.Black : Colors.White;
            }
            catch (Exception)
            {
                return Colors.Black; // Fallback color
            }
        }
    }
}