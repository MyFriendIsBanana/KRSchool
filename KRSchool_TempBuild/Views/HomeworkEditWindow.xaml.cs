using System.Linq;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using KRSCHOOL.Models;
using KRSCHOOL.Helpers;
using Microsoft.Win32;
using System.IO;

namespace KRSCHOOL
{
    public partial class HomeworkEditWindow : Window
    {
        private HomeworkSubmission _submission;
        private Schedule _targetSchedule;
        private SchoolDbContext _context;
        private bool _isAssigningMode = false;

        public HomeworkEditWindow(HomeworkSubmission submission)
        {
            InitializeComponent();
            _submission = submission;
            _context = new SchoolDbContext();
            
            _isAssigningMode = (Session.CurrentRole == "Вчитель" && submission.SubmissionId == 0);

            // Завантажуємо розклад з фільтрацією по ролі
            var scheduleQuery = _context.Schedules.Include(s => s.Subject).Include(s => s.Class).AsQueryable();
            
            if (Session.CurrentRole == "Вчитель")
            {
                var teacher = _context.Teachers.FirstOrDefault(t => t.UserId == Session.CurrentUserId);
                if (teacher != null) scheduleQuery = scheduleQuery.Where(s => s.TeacherId == teacher.TeacherId);
                
                if (_isAssigningMode)
                {
                    LblFile.Text = "Скидання завдання:"; // As requested: "не файл рішення а скидання завдання"
                    StudentPanel.Visibility = Visibility.Collapsed;
                    ClassPanel.Visibility = Visibility.Visible;
                    ReviewPanel.Visibility = Visibility.Collapsed;
                    CmbClass.ItemsSource = _context.Classes.ToList();
                    CmbClass.DisplayMemberPath = "ClassName";
                    CmbClass.SelectedValuePath = "ClassId";
                }
                else
                {
                    LblFile.Text = "Файл рішення:";
                    ReviewPanel.Visibility = Visibility.Visible;
                    CmbStudent.Visibility = Visibility.Collapsed;
                    TxtStudentReadOnly.Visibility = Visibility.Visible;
                    var student = _context.Students.Find(submission.StudentId);
                    if (student != null) TxtStudentReadOnly.Text = $"{student.LastName} {student.FirstName}";
                }
            }
            else if (Session.CurrentRole == "Учень")
            {
                StudentPanel.Visibility = Visibility.Collapsed;
                if (Session.AssociatedStudentId > 0)
                {
                    var student = _context.Students.Find(Session.AssociatedStudentId);
                    if (student != null) scheduleQuery = scheduleQuery.Where(s => s.ClassId == student.ClassId);
                }
                LblFile.Text = "Скидання завдання:"; // "не файл рішення а скидання завдання"
                
                // Якщо є відгук, показуємо його, інакше ховаємо до перевірки
                if (string.IsNullOrEmpty(submission.TeacherFeedback) && !submission.GradeValue.HasValue)
                    ReviewPanel.Visibility = Visibility.Collapsed;
                else
                    ReviewPanel.Visibility = Visibility.Visible;

                TxtFeedback.IsReadOnly = true;
                TxtGrade.IsReadOnly = true;
            }

            var schedules = scheduleQuery.Select(s => new { ID = s.ScheduleId, Name = $"{s.Subject.SubjectName} ({s.Class.ClassName}, День {s.DayOfWeek})" }).ToList();
            CmbSchedule.ItemsSource = schedules;
            CmbSchedule.DisplayMemberPath = "Name";
            CmbSchedule.SelectedValuePath = "ID";

            if (schedules.Count == 1) CmbSchedule.SelectedIndex = 0; // Автовибір якщо один урок

            if (!_isAssigningMode)
            {
                CmbStudent.ItemsSource = _context.Students.ToList();
                CmbStudent.DisplayMemberPath = "LastName";
                CmbStudent.SelectedValuePath = "StudentId";
            }

            if (_submission.SubmissionId > 0)
            {
                CmbSchedule.SelectedValue = _submission.ScheduleId;
                CmbStudent.SelectedValue = _submission.StudentId;
                TxtFile.Text = _submission.FilePath;
                TxtFeedback.Text = _submission.TeacherFeedback;
                TxtGrade.Text = _submission.GradeValue?.ToString() ?? "";
            }
            else if (Session.CurrentRole == "Учень")
            {
                CmbStudent.SelectedValue = Session.AssociatedStudentId;
            }
        }

        private void BtnBrowseFile_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == true)
            {
                TxtFile.Text = ofd.FileName;
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (CmbSchedule.SelectedValue == null) { MessageBox.Show("Оберіть урок!"); return; }
            
            if (_isAssigningMode)
            {
                // Режим призначення завдання класу (зберігаємо в Schedule)
                int scheduleId = (int)CmbSchedule.SelectedValue;
                var schedule = _context.Schedules.Find(scheduleId);
                if (schedule != null)
                {
                    schedule.HomeworkFilePath = CopyToHomeworksDir(TxtFile.Text);
                    _context.SaveChanges();
                    KRSCHOOL.Helpers.AuditHelper.LogAction("Призначено ДЗ", $"Урок ID: {scheduleId}");
                    DialogResult = true;
                    Close();
                }
                return;
            }

            if (CmbStudent.SelectedValue == null && Session.CurrentRole != "Учень") { MessageBox.Show("Оберіть учня!"); return; }

            if (_submission.SubmissionId == 0) _context.HomeworkSubmissions.Add(_submission);
            else _context.HomeworkSubmissions.Update(_submission);

            _submission.ScheduleId = (int)CmbSchedule.SelectedValue;
            if (CmbStudent.SelectedValue != null) _submission.StudentId = (int)CmbStudent.SelectedValue;
            
            _submission.FilePath = CopyToHomeworksDir(TxtFile.Text);
            _submission.TeacherFeedback = TxtFeedback.Text;
            
            if (int.TryParse(TxtGrade.Text, out int gr)) _submission.GradeValue = gr;
            else _submission.GradeValue = null;
            
            if (_submission.SubmissionId == 0) _submission.SubmissionDate = DateTime.Now;

            _context.SaveChanges();
            KRSCHOOL.Helpers.AuditHelper.LogAction(_submission.SubmissionId == 0 ? "Здано ДЗ" : "Оцінено ДЗ", $"ID учня: {_submission.StudentId}");
            DialogResult = true;
            Close();
        }

        private string CopyToHomeworksDir(string sourcePath)
        {
            if (string.IsNullOrEmpty(sourcePath) || !File.Exists(sourcePath)) return sourcePath;
            if (sourcePath.StartsWith(PathHelper.HomeworksDir)) return sourcePath;

            try 
            { 
                string newPath = Path.Combine(PathHelper.HomeworksDir, Path.GetFileName(sourcePath));
                File.Copy(sourcePath, newPath, true); 
                return newPath; 
            } 
            catch { return sourcePath; }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e) => Close();
    }
}
