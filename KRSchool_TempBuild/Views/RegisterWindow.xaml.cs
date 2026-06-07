using System;
using System.Linq;
using System.Windows;
using KRSCHOOL.Models;

namespace KRSCHOOL
{
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
            try
            {
                using (var context = new SchoolDbContext())
                {
                    CmbClass.ItemsSource = context.Classes.ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не вдалося завантажити список класів. Можливо, база даних недоступна.\n\n" + ex.Message, "Помилка бази даних", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Window_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (e.ChangedButton == System.Windows.Input.MouseButton.Left)
                this.DragMove();
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtUsername.Text) || string.IsNullOrWhiteSpace(TxtPassword.Text) ||
                string.IsNullOrWhiteSpace(TxtFirstName.Text) || string.IsNullOrWhiteSpace(TxtLastName.Text))
            {
                MessageBox.Show("Заповніть усі текстові поля!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (var context = new SchoolDbContext())
                {
                    if (context.Users.Any(u => u.Username == TxtUsername.Text))
                    {
                        MessageBox.Show("Такий логін вже існує!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    var studentRole = context.Roles.FirstOrDefault(r => r.RoleName == "Учень") ?? new Role { RoleId = 3 };

                    var newUser = new User
                    {
                        Username = TxtUsername.Text.Trim(),
                        PasswordHash = KRSCHOOL.Helpers.SecurityHelper.HashPassword(TxtPassword.Text),
                        OriginalPassword = TxtPassword.Text,
                        RoleId = studentRole.RoleId,
                        IsActive = true
                    };
                    context.Users.Add(newUser);
                    context.SaveChanges();

                    var student = new Student {
                        UserId = newUser.UserId,
                        FirstName = TxtFirstName.Text.Trim(),
                        LastName = TxtLastName.Text.Trim(),
                        DateOfBirth = DateOnly.FromDateTime(DateTime.Now.AddYears(-15)),
                        ParentContact = "Не вказано",
                        ClassId = CmbClass.SelectedValue != null ? (int?)CmbClass.SelectedValue : null
                    };
                    context.Students.Add(student);
                    context.SaveChanges();

                    MessageBox.Show("Реєстрація успішна! Тепер ви можете увійти.", "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.DialogResult = true;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Виникла помилка під час реєстрації:\n\n" + ex.Message, "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
