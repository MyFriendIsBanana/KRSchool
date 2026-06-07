using System;
using System.Linq;
using System.Windows;
using KRSCHOOL.Models;

namespace KRSCHOOL
{
    public partial class UserEditWindow : Window
    {
        private User _user;
        private bool _isNew;

        public UserEditWindow(User user)
        {
            InitializeComponent();
            _user = user;
            _isNew = user.UserId == 0;

            var roles = new[]
            {
                new { RoleName = "Admin", RoleDisplayName = "Адміністратор" },
                new { RoleName = "Teacher", RoleDisplayName = "Вчитель" },
                new { RoleName = "Student", RoleDisplayName = "Учень" },
                new { RoleName = "Parent", RoleDisplayName = "Батьки" }
            };
            CmbRole.ItemsSource = roles;

            if (!_isNew)
            {
                TxtUsername.Text = _user.Username;
                TxtPassword.Text = _user.OriginalPassword;
                CmbRole.SelectedValue = _user.RoleName;
                ChkIsActive.IsChecked = _user.IsActive;
            }
            else
            {
                ChkIsActive.IsChecked = true;
            }
        }

        private void Window_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e) { if (e.ChangedButton == System.Windows.Input.MouseButton.Left) this.DragMove(); }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtUsername.Text) || string.IsNullOrWhiteSpace(TxtPassword.Text) || CmbRole.SelectedValue == null)
            {
                MessageBox.Show("Заповніть усі необхідні поля!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var context = new SchoolDbContext())
            {
                if (context.Users.Any(u => u.Username == TxtUsername.Text && u.UserId != _user.UserId))
                {
                    MessageBox.Show("Такий логін вже використовується!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!_isNew) context.Users.Attach(_user);
                
                _user.Username = TxtUsername.Text.Trim();
                _user.OriginalPassword = TxtPassword.Text;
                _user.PasswordHash = KRSCHOOL.Helpers.SecurityHelper.HashPassword(TxtPassword.Text);
                _user.RoleName = (string)CmbRole.SelectedValue;
                _user.IsActive = ChkIsActive.IsChecked == true;

                if (_isNew) context.Users.Add(_user);
                
                context.SaveChanges();
            }
            this.DialogResult = true;
            this.Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
