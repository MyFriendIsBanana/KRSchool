using System.Linq;
using System.Windows;
using System.Windows.Controls;
using KRSCHOOL.Models;
using Microsoft.EntityFrameworkCore;

namespace KRSCHOOL
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            LoadRememberedUser();
        }

        private void LoadRememberedUser()
        {
            try
            {
                if (System.IO.File.Exists("login.dat"))
                {
                    string[] lines = System.IO.File.ReadAllLines("login.dat");
                    if (lines.Length >= 2)
                    {
                        TxtUsername.Text = lines[0];
                        PwdPassword.Password = lines[1];
                        ChkRememberMe.IsChecked = true;
                    }
                }
            }
            catch { }
        }

        private void SaveRememberedUser(string user, string pass)
        {
            try
            {
                if (ChkRememberMe.IsChecked == true)
                    System.IO.File.WriteAllLines("login.dat", new[] { user, pass });
                else if (System.IO.File.Exists("login.dat"))
                    System.IO.File.Delete("login.dat");
            }
            catch { }
        }

        private void Window_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (e.ChangedButton == System.Windows.Input.MouseButton.Left)
                this.DragMove();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string username = TxtUsername.Text.Trim();
            string password = PwdPassword.Visibility == Visibility.Visible ? PwdPassword.Password : TxtPassword.Text;
            string hashedPassword = KRSCHOOL.Helpers.SecurityHelper.HashPassword(password);

            try
            {
                using (var context = new SchoolDbContext())
                {
                    var user = context.Users.AsEnumerable()
                        .FirstOrDefault(u => u.Username.Trim().ToLower() == username.ToLower() 
                                           && u.PasswordHash.Trim().ToLower() == hashedPassword.ToLower());

                    if (user != null)
                    {
                        Session.CurrentUserId = user.UserId;
                        Session.CurrentUsername = user.Username;
                        Session.CurrentRole = user.RoleName;

                        if (user.RoleName == "Вчитель" || user.RoleName == "Teacher")
                        {
                            var teacher = context.Teachers.FirstOrDefault(t => t.UserId == user.UserId);
                            Session.AssociatedTeacherId = teacher?.TeacherId;
                        }
                        else if (user.RoleName == "Учень" || user.RoleName == "Student")
                        {
                            var student = context.Students.FirstOrDefault(s => s.UserId == user.UserId);
                            Session.AssociatedStudentId = student?.StudentId;
                        }
                        else if (user.RoleName == "Батьки" || user.RoleName == "Parent")
                        {
                            var student = context.Students.FirstOrDefault(s => s.ParentTelegram == user.Username || s.ParentPhone == user.Username || s.ParentName == user.Username);
                            Session.AssociatedStudentId = student?.StudentId;
                            Session.AssociatedParentId = user.UserId;
                        }

                        SaveRememberedUser(username, password);
                        MainWindow mainWindow = new MainWindow();
                        Application.Current.MainWindow = mainWindow;
                        mainWindow.Show();
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Невірний логін або пароль!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Помилка підключення до бази даних!\n\nДеталі: {ex.Message}", "Помилка сервера", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                RegisterWindow regWin = new RegisterWindow();
                regWin.ShowDialog();
            }
            catch (System.Exception ex)
            {
                System.IO.File.WriteAllText("crash_log.txt", ex.ToString());
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void BtnFaceID_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            string originalContent = btn.Content.ToString();
            btn.Content = "⌛ Сканування...";
            btn.IsEnabled = false;

            await Task.Delay(2000); // Симуляція сканування

            using (var context = new SchoolDbContext())
            {
                var admin = context.Users.FirstOrDefault(u => u.RoleName == "Admin" || u.RoleName == "Адміністратор" || u.Username == "superadmin"); // Пошук адміністратора для демо
                if (admin != null)
                {
                    Session.CurrentUserId = admin.UserId;
                    Session.CurrentUsername = admin.Username;
                    Session.CurrentRole = admin.RoleName;

                    MainWindow mainWindow = new MainWindow();
                    Application.Current.MainWindow = mainWindow;
                    mainWindow.Show();
                    this.Close();
                }
                else
                {
                    btn.Content = originalContent;
                    btn.IsEnabled = true;
                    MessageBox.Show("Face ID не розпізнано. Спробуйте звичайний вхід.");
                }
            }
        }

        private void ChkShowPassword_CheckedChanged(object sender, RoutedEventArgs e)
        {
            if (PwdPassword.Visibility == Visibility.Visible)
            {
                TxtPassword.Text = PwdPassword.Password;
                TxtPassword.Visibility = Visibility.Visible;
                PwdPassword.Visibility = Visibility.Collapsed;
                ((Button)sender).Content = "Приховати";
            }
            else
            {
                PwdPassword.Password = TxtPassword.Text;
                TxtPassword.Visibility = Visibility.Collapsed;
                PwdPassword.Visibility = Visibility.Visible;
                ((Button)sender).Content = "Показати";
            }
        }
        // Theme buttons removed from login screen to enforce a clean ambient look
    }
}
