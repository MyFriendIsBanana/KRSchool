using System;
using System.Linq;
using System.Windows;
using KRSCHOOL.Models;

namespace KRSCHOOL
{
    public partial class ScheduleEditWindow : Window
    {
        private Schedule _schedule;
        private bool _isNew;

        public ScheduleEditWindow(Schedule schedule)
        {
            InitializeComponent();
            _schedule = schedule;
            _isNew = schedule.ScheduleId == 0;

            using (var context = new SchoolDbContext())
            {
                CmbClass.ItemsSource = context.Classes.ToList();
                CmbSubject.ItemsSource = context.Subjects.ToList();
                
                var teachers = context.Teachers.Select(t => new { t.TeacherId, FullName = t.LastName + " " + t.FirstName }).ToList();
                CmbTeacher.ItemsSource = teachers;
                CmbTeacher.DisplayMemberPath = "FullName";
            }

            if (!_isNew)
            {
                CmbClass.SelectedValue = _schedule.ClassId;
                CmbSubject.SelectedValue = _schedule.SubjectId;
                CmbTeacher.SelectedValue = _schedule.TeacherId;
                CmbDay.SelectedIndex = _schedule.DayOfWeek - 1;
                TxtLesson.Text = _schedule.LessonNumber.ToString();
                TxtRoom.Text = _schedule.Room;
            }
            else
            {
                CmbDay.SelectedIndex = 0;
            }
        }

        private void Window_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e) { if (e.ChangedButton == System.Windows.Input.MouseButton.Left) this.DragMove(); }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (CmbClass.SelectedValue == null || CmbSubject.SelectedValue == null || CmbTeacher.SelectedValue == null || 
                !int.TryParse(TxtLesson.Text, out int lessonNum) || lessonNum < 1 || lessonNum > 10)
            {
                MessageBox.Show("Заповніть всі поля коректно (номер уроку від 1 до 10)!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var context = new SchoolDbContext())
            {
                if (!_isNew) context.Schedules.Attach(_schedule);
                
                _schedule.ClassId = (int)CmbClass.SelectedValue;
                _schedule.SubjectId = (int)CmbSubject.SelectedValue;
                _schedule.TeacherId = (int)CmbTeacher.SelectedValue;
                _schedule.DayOfWeek = CmbDay.SelectedIndex + 1;
                _schedule.LessonNumber = lessonNum;
                _schedule.Room = TxtRoom.Text.Trim();

                if (_isNew) context.Schedules.Add(_schedule);
                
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

