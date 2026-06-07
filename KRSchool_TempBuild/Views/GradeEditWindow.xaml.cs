using System;
using System.Linq;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using KRSCHOOL.Models;
using KRSCHOOL.Helpers;

namespace KRSCHOOL
{
    public partial class GradeEditWindow : Window
    {
        private Grade _grade;
        private bool _isNew;

        public GradeEditWindow(Grade grade)
        {
            InitializeComponent();
            _grade = grade;
            _isNew = grade.GradeId == 0;

            using (var context = new SchoolDbContext())
            {
                var students = context.Students.Select(s => new { s.StudentId, FullName = s.LastName + " " + s.FirstName }).ToList();
                CmbStudent.ItemsSource = students;
                CmbStudent.DisplayMemberPath = "FullName";

                CmbSubject.ItemsSource = context.Subjects.ToList();
            }

            if (!_isNew)
            {
                CmbStudent.SelectedValue = _grade.StudentId;
                CmbSubject.SelectedValue = _grade.SubjectId;
                DpDate.SelectedDate = _grade.Date.ToDateTime(new TimeOnly(0, 0));
                TxtValue.Text = _grade.Value.ToString();
                CmbGradeType.Text = _grade.GradeType;
            }
            else
            {
                DpDate.SelectedDate = DateTime.Now;
                CmbGradeType.SelectedIndex = 0;
            }
        }

        private void Window_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e) { if (e.ChangedButton == System.Windows.Input.MouseButton.Left) this.DragMove(); }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (CmbStudent.SelectedValue == null || CmbSubject.SelectedValue == null)
            {
                MessageBox.Show("Оберіть учня та предмет!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(TxtValue.Text, out int val) || val < 1 || val > 12)
            {
                MessageBox.Show("Оцінка має бути від 1 до 12!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var context = new SchoolDbContext())
            {
                if (!_isNew)
                {
                    context.Grades.Attach(_grade);
                }

                _grade.StudentId = (int)CmbStudent.SelectedValue;
                _grade.SubjectId = (int)CmbSubject.SelectedValue;
                _grade.Date = DateOnly.FromDateTime(DpDate.SelectedDate.Value);
                _grade.Value = val;
                _grade.GradeType = CmbGradeType.Text;

                if (_isNew)
                {
                    if (Session.CurrentRole == "Вчитель" && Session.AssociatedTeacherId.HasValue)
                        _grade.TeacherId = Session.AssociatedTeacherId.Value;
                    else
                        _grade.TeacherId = context.Teachers.First().TeacherId;

                    context.Grades.Add(_grade);
                }

                context.SaveChanges();

                // Get student to send Telegram notification
                var studentInfo = context.Students
                    .Include(s => s.User)
                    .FirstOrDefault(s => s.StudentId == _grade.StudentId);
                    
                var subjectInfo = context.Subjects.FirstOrDefault(s => s.SubjectId == _grade.SubjectId);

                if (studentInfo != null && studentInfo.User != null && !string.IsNullOrEmpty(studentInfo.User.TelegramChatId))
                {
                    string message = $"🎓 Нова оцінка!\n\nУчень: {studentInfo.LastName} {studentInfo.FirstName}\nПредмет: {subjectInfo?.SubjectName}\nОцінка: {val} ({_grade.GradeType})\nДата: {_grade.Date}";
                    _ = TelegramBotService.SendMessageAsync(studentInfo.User.TelegramChatId, message);
                }

                if (val <= 3) {
                    var res = MessageBox.Show("Оцінка низька! Надіслати email-сповіщення батькам?", "Сповіщення", MessageBoxButton.YesNo, MessageBoxImage.Question);
                    if (res == MessageBoxResult.Yes) {
                        MessageBox.Show("Email успішно надіслано батькам!", "Email відправка", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }

                // Add XP to student
                Application.Current.Dispatcher.Invoke(() => {
                    var mainWin = Application.Current.Windows.OfType<MainWindow>().FirstOrDefault();
                    mainWin?.AddXP(50); // 50 XP for any activity
                });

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
