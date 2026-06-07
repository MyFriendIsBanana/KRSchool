using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace KRSCHOOL.Views
{
    public partial class ThemeSettingsWindow : Window
    {
        private bool _isInitializing = true;

        public ThemeSettingsWindow()
        {
            InitializeComponent();
            LoadCurrentColors();
            CmbPresets.SelectedIndex = 0;
            
            // Set font combobox based on current font
            var currentFont = Application.Current.Resources["AppFontFamily"] as FontFamily;
            if (currentFont != null)
            {
                foreach (ComboBoxItem item in CmbFonts.Items)
                {
                    if (item.Content.ToString() == currentFont.Source)
                    {
                        CmbFonts.SelectedItem = item;
                        break;
                    }
                }
            }
            if (CmbFonts.SelectedItem == null) CmbFonts.SelectedIndex = 0;

            _isInitializing = false;
        }

        private void LoadCurrentColors()
        {
            TxtBackground.Text = GetColorHex("AppBackgroundBrush");
            TxtSurface.Text = GetColorHex("AppSurfaceBrush");
            TxtAccent.Text = GetColorHex("AppAccentBrush");
            TxtText.Text = GetColorHex("AppTextBrush");
        }

        private string GetColorHex(string resourceKey)
        {
            if (Application.Current.Resources[resourceKey] is SolidColorBrush brush)
            {
                return brush.Color.ToString();
            }
            return "";
        }

        private void CmbPresets_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isInitializing || CmbPresets.SelectedItem == null) return;

            string preset = ((ComboBoxItem)CmbPresets.SelectedItem).Content.ToString();
            switch (preset)
            {
                case "Смарагдовий (Dark Emerald)":
                    TxtBackground.Text = "#0F172A";
                    TxtSurface.Text = "#1E293B";
                    TxtAccent.Text = "#10B981";
                    TxtText.Text = "#F8FAFC";
                    break;
                case "Неоновий синій (Neon Blue)":
                    TxtBackground.Text = "#0A0A0A";
                    TxtSurface.Text = "#171717";
                    TxtAccent.Text = "#3B82F6";
                    TxtText.Text = "#F3F4F6";
                    break;
                case "Пурпуровий (Deep Purple)":
                    TxtBackground.Text = "#1E1B4B";
                    TxtSurface.Text = "#312E81";
                    TxtAccent.Text = "#8B5CF6";
                    TxtText.Text = "#E0E7FF";
                    break;
                case "Світлий режим (Light)":
                    TxtBackground.Text = "#F3F4F6";
                    TxtSurface.Text = "#FFFFFF";
                    TxtAccent.Text = "#3B82F6";
                    TxtText.Text = "#111827";
                    break;
                case "Криваво-червоний (Crimson)":
                    TxtBackground.Text = "#1A0505";
                    TxtSurface.Text = "#2A0A0A";
                    TxtAccent.Text = "#E11D48";
                    TxtText.Text = "#FFE4E6";
                    break;
            }
            
            // Auto apply if not custom
            if (preset != "Свій варіант (Custom)")
            {
                BtnApply_Click(null, null);
            }
        }

        private void CmbFonts_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isInitializing || CmbFonts.SelectedItem == null) return;
            string fontName = ((ComboBoxItem)CmbFonts.SelectedItem).Content.ToString();
            Application.Current.Resources["AppFontFamily"] = new FontFamily(fontName);
            
            // Reapply typography styles dynamically
            var style = new Style(typeof(TextBlock));
            style.Setters.Add(new Setter(TextBlock.FontFamilyProperty, new FontFamily(fontName)));
            Application.Current.Resources[typeof(TextBlock)] = style;

            var labelStyle = new Style(typeof(Label));
            labelStyle.Setters.Add(new Setter(Label.FontFamilyProperty, new FontFamily(fontName)));
            Application.Current.Resources[typeof(Label)] = labelStyle;

            var btnStyle = new Style(typeof(Button), Application.Current.Resources["ModernButton"] as Style);
            btnStyle.Setters.Add(new Setter(Button.FontFamilyProperty, new FontFamily(fontName)));
            Application.Current.Resources[typeof(Button)] = btnStyle;
        }

        private void BtnApply_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ApplyColor("AppBackgroundBrush", TxtBackground.Text);
                ApplyColor("AppSurfaceBrush", TxtSurface.Text);
                ApplyColor("AppAccentBrush", TxtAccent.Text);
                ApplyColor("AppTextBrush", TxtText.Text);
                
                if (Application.Current.Resources["AppSurfaceBrush"] is SolidColorBrush surface)
                {
                    // For Light mode, we subtract to get border. For Dark, we add.
                    bool isLight = surface.Color.R > 200 && surface.Color.G > 200 && surface.Color.B > 200;
                    
                    if (isLight)
                    {
                        var lightSurface = Color.FromArgb(255, (byte)Math.Max(0, surface.Color.R - 10), (byte)Math.Max(0, surface.Color.G - 10), (byte)Math.Max(0, surface.Color.B - 10));
                        Application.Current.Resources["AppSurfaceLightBrush"] = new SolidColorBrush(lightSurface);
                        
                        var border = Color.FromArgb(255, (byte)Math.Max(0, surface.Color.R - 30), (byte)Math.Max(0, surface.Color.G - 30), (byte)Math.Max(0, surface.Color.B - 30));
                        Application.Current.Resources["AppBorderBrush"] = new SolidColorBrush(border);

                        var muted = Color.FromArgb(255, 107, 114, 128); // Gray 500
                        Application.Current.Resources["AppMutedTextBrush"] = new SolidColorBrush(muted);
                    }
                    else
                    {
                        var lightSurface = Color.FromArgb(255, (byte)Math.Min(255, surface.Color.R + 20), (byte)Math.Min(255, surface.Color.G + 20), (byte)Math.Min(255, surface.Color.B + 20));
                        Application.Current.Resources["AppSurfaceLightBrush"] = new SolidColorBrush(lightSurface);
                        
                        var border = Color.FromArgb(255, (byte)Math.Max(0, surface.Color.R - 15), (byte)Math.Max(0, surface.Color.G - 15), (byte)Math.Max(0, surface.Color.B - 15));
                        Application.Current.Resources["AppBorderBrush"] = new SolidColorBrush(border);

                        var muted = Color.FromArgb(255, 148, 163, 184); // Slate 400
                        Application.Current.Resources["AppMutedTextBrush"] = new SolidColorBrush(muted);
                    }
                }

                if (sender != null) // only show if button clicked manually
                {
                    MessageBox.Show("Новий дизайн успішно застосовано!", "Дизайн", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка кольору. Перевірте правильність HEX коду (наприклад #FF0000). Деталі: " + ex.Message, "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ApplyColor(string key, string hex)
        {
            if (!string.IsNullOrWhiteSpace(hex))
            {
                var color = (Color)ColorConverter.ConvertFromString(hex);
                Application.Current.Resources[key] = new SolidColorBrush(color);
            }
        }

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            CmbPresets.SelectedIndex = 1; // "Смарагдовий (Dark Emerald)"
        }
    }
}
