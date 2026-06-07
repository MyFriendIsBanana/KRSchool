using System;
using System.IO;
using System.Linq;
using System.Windows;
using Microsoft.Win32;
using Microsoft.EntityFrameworkCore;
using KRSCHOOL.Models;
using KRSCHOOL.Helpers;
using System.Diagnostics;

namespace KRSCHOOL
{
    public partial class HomeworkLessonWindow : Window
    {
        private Schedule _schedule;
        private SchoolDbContext _context;

        public HomeworkLessonWindow(Schedule schedule)
        {
            InitializeComponent();
            _schedule = schedule;
            _context = new SchoolDbContext();
            
            LoadData();
        }

        private void LoadData()
        {
            TxtHeader.Text = $"ДЗ: {_schedule.Subject?.SubjectName}";
            TxtSubHeader.Text = $"Клас: {_schedule.Class?.ClassName} | День: {_schedule.DayOfWeek}, Урок: {_schedule.LessonNumber}";
            TxtHomeworkDesc.Text = _schedule.HomeworkText;

            if (Session.CurrentRole == "Вчитель" || Session.CurrentRole == "Адміністратор")
            {
                TeacherOnlyPanel.Visibility = Visibility.Visible;
                TabSubmissions.Visibility = Visibility.Visible;
                LoadSubmissions();
            }
            else if (Session.CurrentRole == "Учень")
            {
                StudentOnlyPanel.Visibility = Visibility.Visible;
                TxtHomeworkDesc.IsReadOnly = true;
                CheckSubmissionStatus();
            }
        }

        private void LoadSubmissions()
        {
            var subs = _context.HomeworkSubmissions
                .Include(h => h.Student)
                .Where(h => h.ScheduleId == _schedule.ScheduleId)
                .Select(h => new {
                    StudentName = h.Student.LastName + " " + h.Student.FirstName,
                    Date = h.SubmissionDate,
                    FilePath = h.FilePath
                }).ToList();
            DgSubmissions.ItemsSource = subs;
        }

        private void CheckSubmissionStatus()
        {
            var sub = _context.HomeworkSubmissions
                .FirstOrDefault(h => h.ScheduleId == _schedule.ScheduleId && h.StudentId == Session.AssociatedStudentId);
            
            if (sub != null)
            {
                TxtSubmissionStatus.Text = "✅ Здано: " + sub.SubmissionDate.ToString("g");
                TxtSubmissionStatus.Foreground = System.Windows.Media.Brushes.LightGreen;
                BtnUpload.Content = "🔄 Перездати ДЗ";
            }
        }

        private void BtnSaveHomework_Click(object sender, RoutedEventArgs e)
        {
            var dbSchedule = _context.Schedules.Find(_schedule.ScheduleId);
            if (dbSchedule != null)
            {
                dbSchedule.HomeworkText = TxtHomeworkDesc.Text;
                _context.SaveChanges();
                MessageBox.Show("Домашнє завдання збережено!");
                this.DialogResult = true;
            }
        }

        private void BtnUpload_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Files (*.jpg;*.jpeg;*.png;*.mp4;*.pdf;*.docx)|*.jpg;*.jpeg;*.png;*.mp4;*.pdf;*.docx|All files (*.*)|*.*";
            
            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    string fileName = Path.GetFileName(openFileDialog.FileName);
                    string targetPath = Path.Combine(PathHelper.SubmissionsDir, $"{Guid.NewGuid()}_{fileName}");
                    File.Copy(openFileDialog.FileName, targetPath);

                    var existing = _context.HomeworkSubmissions
                        .FirstOrDefault(h => h.ScheduleId == _schedule.ScheduleId && h.StudentId == Session.AssociatedStudentId);

                    if (existing != null)
                    {
                        existing.SubmissionDate = DateTime.Now;
                        existing.FilePath = targetPath;
                    }
                    else
                    {
                        var submission = new HomeworkSubmission
                        {
                            ScheduleId = _schedule.ScheduleId,
                            StudentId = Session.AssociatedStudentId ?? 0,
                            SubmissionDate = DateTime.Now,
                            FilePath = targetPath
                        };
                        _context.HomeworkSubmissions.Add(submission);
                    }

                    _context.SaveChanges();
                    MessageBox.Show("Файл успішно завантажено!");
                    CheckSubmissionStatus();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка завантаження: " + ex.Message);
                }
            }
        }

        private void BtnOpenFile_Click(object sender, RoutedEventArgs e)
        {
            string path = (sender as FrameworkElement)?.Tag?.ToString();
            if (!string.IsNullOrEmpty(path) && File.Exists(path))
            {
                Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
            }
            else
            {
                MessageBox.Show("Файл не знайдено!");
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
