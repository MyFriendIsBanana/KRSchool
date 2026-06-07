using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using KRSCHOOL.Models;

namespace KRSCHOOL
{
    public partial class TurnstileWindow : Window
    {
        private SchoolDbContext _context;

        public TurnstileWindow()
        {
            InitializeComponent();
            _context = new SchoolDbContext();
            TxtStudentId.Focus();
        }

        private void TxtStudentId_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                ProcessAccess("Вхід");
            }
        }

        private void BtnEnter_Click(object sender, RoutedEventArgs e) => ProcessAccess("Вхід");
        private void BtnExit_Click(object sender, RoutedEventArgs e) => ProcessAccess("Вихід");

        private void ProcessAccess(string direction)
        {
            if (!int.TryParse(TxtStudentId.Text.Trim(), out int studentId))
            {
                ShowResult("❌ Помилка зчитування. Введіть коректний числовий ID.", Colors.Red);
                return;
            }

            var student = _context.Students.Find(studentId);
            if (student == null)
            {
                ShowResult($"❌ Учня з ID {studentId} не знайдено в базі!", Colors.Red);
                return;
            }

            var log = new AccessLog
            {
                StudentId = studentId,
                AccessTime = DateTime.Now,
                Direction = direction
            };
            
            _context.AccessLogs.Add(log);
            _context.SaveChanges();

            string colorHex = direction == "Вхід" ? "#10B981" : "#F59E0B";
            ShowResult($"✅ {student.LastName} {student.FirstName} - {direction} дозволено!\nЧас: {log.AccessTime:HH:mm:ss}", (Color)ColorConverter.ConvertFromString(colorHex));
            
            KRSCHOOL.Helpers.AuditHelper.LogAction("СКУД", $"{student.LastName} {student.FirstName} ({direction})");

            TxtStudentId.Text = "";
            TxtStudentId.Focus();
        }

        private void ShowResult(string message, Color color)
        {
            TxtResult.Text = message;
            TxtResult.Foreground = new SolidColorBrush(color);
        }
    }
}
