using System;
using System.Linq;
using System.Windows;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using KRSCHOOL.Models;
using KRSCHOOL.Helpers;
using System.IO;

namespace KRSCHOOL
{
    public partial class SettingsWindow : Window
    {
        private User _user;
        private string _tempAvatarPath;

        public SettingsWindow()
        {
            InitializeComponent();
            LoadUserData();
        }

        private void LoadUserData()
        {
            using (var ctx = new SchoolDbContext())
            {
                _user = ctx.Users.FirstOrDefault(u => u.Username == Session.CurrentUsername);
                if (_user == null) return;

                if (!string.IsNullOrEmpty(_user.AvatarPath) && File.Exists(_user.AvatarPath))
                {
                    ImgAvatar.Source = new BitmapImage(new Uri(_user.AvatarPath));
                }

                RbDark.IsChecked = _user.ThemePreference == "Dark" || string.IsNullOrEmpty(_user.ThemePreference);
                RbLight.IsChecked = _user.ThemePreference == "Light";
            }
        }

        private void BtnUploadAvatar_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog op = new OpenFileDialog();
            op.Title = "Оберіть аватар";
            op.Filter = "Зображення (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";
            if (op.ShowDialog() == true)
            {
                _tempAvatarPath = op.FileName;
                ImgAvatar.Source = new BitmapImage(new Uri(op.FileName));
            }
        }

        private void Theme_Checked(object sender, RoutedEventArgs e)
        {
            if (RbLight.IsChecked == true && App.IsDarkTheme) App.ChangeTheme();
            else if (RbDark.IsChecked == true && !App.IsDarkTheme) App.ChangeTheme();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            using (var ctx = new SchoolDbContext())
            {
                var dbUser = ctx.Users.Find(_user.UserId);
                if (dbUser != null)
                {
                    if (!string.IsNullOrEmpty(_tempAvatarPath))
                    {
                        string ext = Path.GetExtension(_tempAvatarPath);
                        string newPath = Path.Combine(PathHelper.AvatarsDir, $"avatar_{dbUser.UserId}{ext}");
                        File.Copy(_tempAvatarPath, newPath, true);
                        dbUser.AvatarPath = newPath;
                    }
                    dbUser.ThemePreference = RbDark.IsChecked == true ? "Dark" : "Light";
                    ctx.SaveChanges();
                }
            }
            MessageBox.Show("Налаштування збережено!", "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e) => Close();
    }
}
