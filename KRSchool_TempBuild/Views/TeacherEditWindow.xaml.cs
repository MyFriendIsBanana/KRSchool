using System;
using System.Linq;
using System.Windows;
using KRSCHOOL.Models;

namespace KRSCHOOL
{
    public partial class TeacherEditWindow : Window
    {
        private Teacher _teacher;
        private bool _isNew;

        public TeacherEditWindow(Teacher teacher)
        {
            InitializeComponent();
            _teacher = teacher;
            _isNew = teacher.TeacherId == 0;

            if (!_isNew)
            {
                TxtFirstName.Text = _teacher.FirstName;
                TxtLastName.Text = _teacher.LastName;
                TxtPhone.Text = _teacher.Phone;
                TxtEmail.Text = _teacher.Email;
            }
        }

        private void Window_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e) { if (e.ChangedButton == System.Windows.Input.MouseButton.Left) this.DragMove(); }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtFirstName.Text) || string.IsNullOrWhiteSpace(TxtLastName.Text))
            {
                MessageBox.Show("Заповніть ПІБ!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(TxtPhone.Text))
            {
                MessageBox.Show("Заповніть номер телефону!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var context = new SchoolDbContext())
            {
                if (!_isNew)
                {
                    context.Teachers.Attach(_teacher);
                }
                
                _teacher.FirstName = TxtFirstName.Text.Trim();
                _teacher.LastName = TxtLastName.Text.Trim();
                _teacher.Phone = TxtPhone.Text.Trim();
                _teacher.Email = TxtEmail.Text.Trim();

                if (_isNew)
                {
                    var roleId = context.Roles.FirstOrDefault(r => r.RoleName == "Вчитель")?.RoleId ?? 2;
                    var rnd = new Random();
                    string newPassword = rnd.Next(100000, 999999).ToString();
                    string newUsername = "t_" + _teacher.LastName.ToLower();

                    var newUser = new User {
                        Username = newUsername,
                        PasswordHash = KRSCHOOL.Helpers.SecurityHelper.HashPassword(newPassword),
                        OriginalPassword = newPassword,
                        RoleId = roleId
                    };
                    context.Users.Add(newUser);
                    context.SaveChanges();
                    
                    _teacher.UserId = newUser.UserId;
                    context.Teachers.Add(_teacher);
                    context.SaveChanges();

                    MessageBox.Show($"Вчителя додано!\nЛогін: {newUsername}\nПароль: {newPassword}", "Доступи", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    context.SaveChanges();
                }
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

