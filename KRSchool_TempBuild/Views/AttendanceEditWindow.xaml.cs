using System;
using System.Linq;
using System.Windows;
using KRSCHOOL.Models;
using System.Collections.ObjectModel;
using System.Windows.Controls;

namespace KRSCHOOL
{
    public partial class AttendanceEditWindow : Window
    {
        private readonly SchoolDbContext _context;
        public ObservableCollection<AttendanceRow> AttendanceList { get; set; }

        public AttendanceEditWindow()
        {
            InitializeComponent();
            _context = new SchoolDbContext();
            AttendanceList = new ObservableCollection<AttendanceRow>();
            StudentsDataGrid.ItemsSource = AttendanceList;
            DpDate.SelectedDate = DateTime.Now.Date;
            LoadComboBoxes();
        }

        private void LoadComboBoxes()
        {
            CmbClass.ItemsSource = _context.Classes.ToList();
            CmbClass.DisplayMemberPath = "ClassName";
            CmbClass.SelectedValuePath = "ClassId";

            CmbSubject.ItemsSource = _context.Subjects.ToList();
            CmbSubject.DisplayMemberPath = "SubjectName";
            CmbSubject.SelectedValuePath = "SubjectId";
        }

        private void LoadStudents()
        {
            if (CmbClass.SelectedValue == null || CmbSubject.SelectedValue == null || DpDate.SelectedDate == null)
            {
                AttendanceList.Clear();
                return;
            }

            int classId = (int)CmbClass.SelectedValue;
            int subjectId = (int)CmbSubject.SelectedValue;
            DateOnly date = DateOnly.FromDateTime(DpDate.SelectedDate.Value);

            int dayOfWeek = (int)DpDate.SelectedDate.Value.DayOfWeek;
            if (dayOfWeek == 0) dayOfWeek = 7; 

            var schedule = _context.Schedules.FirstOrDefault(s => s.ClassId == classId && s.SubjectId == subjectId && s.DayOfWeek == dayOfWeek);
            
            var students = _context.Students.Where(s => s.ClassId == classId).ToList();
            AttendanceList.Clear();

            foreach (var student in students)
            {
                var existing = _context.Attendances.FirstOrDefault(a => a.StudentId == student.StudentId && a.ScheduleId == (schedule != null ? schedule.ScheduleId : 0) && a.Date == date);
                
                AttendanceList.Add(new AttendanceRow
                {
                    StudentId = student.StudentId,
                    StudentName = $"{student.LastName} {student.FirstName}",
                    Status = existing != null ? existing.Status : "Присутній",
                    ScheduleId = schedule != null ? schedule.ScheduleId : 0
                });
            }
        }

        private void CmbClass_SelectionChanged(object sender, SelectionChangedEventArgs e) => LoadStudents();
        private void CmbSubject_SelectionChanged(object sender, SelectionChangedEventArgs e) => LoadStudents();
        private void DpDate_SelectedDateChanged(object sender, SelectionChangedEventArgs e) => LoadStudents();

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (AttendanceList.Count == 0)
            {
                MessageBox.Show("Немає списку учнів для збереження.");
                return;
            }
            if (AttendanceList.First().ScheduleId == 0)
            {
                MessageBox.Show("На цей день тижня немає розкладу для обраного предмету та класу. Спочатку додайте розклад!", "Увага", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DateOnly date = DateOnly.FromDateTime(DpDate.SelectedDate.Value);

            foreach (var row in AttendanceList)
            {
                var existing = _context.Attendances.FirstOrDefault(a => a.StudentId == row.StudentId && a.ScheduleId == row.ScheduleId && a.Date == date);
                if (existing != null)
                {
                    existing.Status = row.Status;
                }
                else
                {
                    _context.Attendances.Add(new Attendance
                    {
                        StudentId = row.StudentId,
                        ScheduleId = row.ScheduleId,
                        Date = date,
                        Status = row.Status
                    });
                }
            }
            
            _context.SaveChanges();
            KRSCHOOL.Helpers.AuditHelper.LogAction("Додано відвідуваність", $"Клас ID: {CmbClass.SelectedValue}, Предмет ID: {CmbSubject.SelectedValue}, Дата: {date}");
            
            this.DialogResult = true;
            this.Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }

    public class AttendanceRow
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public string Status { get; set; }
        public int ScheduleId { get; set; }
    }
}
