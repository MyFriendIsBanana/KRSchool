using System;
using System.Linq;
using System.Windows;
using KRSCHOOL.Models;

namespace KRSCHOOL
{
    public partial class StudentEditWindow : Window
    {
        private Student _student;
        private bool _isNew;

        public StudentEditWindow(Student student)
        {
            InitializeComponent();
            _student = student;
            _isNew = student.StudentId == 0;

            using (var context = new SchoolDbContext())
            {
                CmbClass.ItemsSource = context.Classes.ToList();
                CmbClass.DisplayMemberPath = "ClassName";
                CmbClass.SelectedValuePath = "ClassId";
            }

            if (!_isNew)
            {
                TxtFirstName.Text = _student.FirstName;
                TxtLastName.Text = _student.LastName;
                DpDateOfBirth.SelectedDate = _student.DateOfBirth.ToDateTime(new TimeOnly(0,0));
                CmbClass.SelectedValue = _student.ClassId;
                TxtParentName.Text = _student.ParentName;
                TxtParentPhone.Text = _student.ParentPhone;
                TxtParentTelegram.Text = _student.ParentTelegram;
            }
            else
            {
                DpDateOfBirth.SelectedDate = DateTime.Now.AddYears(-15);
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

            if (!DpDateOfBirth.SelectedDate.HasValue || DpDateOfBirth.SelectedDate.Value > DateTime.Now.AddYears(-5))
            {
                MessageBox.Show("Введіть коректну дату народження (учень має бути старше 5 років)!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var context = new SchoolDbContext())
            {
                if (!_isNew)
                {
                    context.Students.Attach(_student);
                }
                
                _student.FirstName = TxtFirstName.Text.Trim();
                _student.LastName = TxtLastName.Text.Trim();
                _student.DateOfBirth = DateOnly.FromDateTime(DpDateOfBirth.SelectedDate.Value);
                
                if (CmbClass.SelectedValue != null)
                    _student.ClassId = (int)CmbClass.SelectedValue;
                else
                    _student.ClassId = null;

                _student.ParentName = TxtParentName.Text.Trim();
                _student.ParentPhone = TxtParentPhone.Text.Trim();
                _student.ParentTelegram = TxtParentTelegram.Text.Trim();

                if (_isNew)
                {
                    var newUser = new User {
                        Username = "s_" + _student.LastName.ToLower(),
                        PasswordHash = KRSCHOOL.Helpers.SecurityHelper.HashPassword("123"),
                        OriginalPassword = "123",
                        RoleName = "Student",
                        IsActive = true
                    };
                    context.Users.Add(newUser);
                    context.SaveChanges();
                    
                    _student.UserId = newUser.UserId;
                    context.Students.Add(_student);
                }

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
