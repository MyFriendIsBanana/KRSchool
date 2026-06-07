using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using KRSCHOOL.Models;
using Microsoft.EntityFrameworkCore;

namespace KRSCHOOL
{
    public partial class ReportWindow : Window
    {
        public ReportWindow()
        {
            InitializeComponent();
            using (var context = new SchoolDbContext())
            {
                var students = context.Students.Select(s => new { s.StudentId, FullName = s.LastName + " " + s.FirstName }).ToList();
                CmbStudent.ItemsSource = students;
                CmbStudent.DisplayMemberPath = "FullName";

                if (Session.CurrentRole == "Учень" && Session.AssociatedStudentId.HasValue)
                {
                    CmbStudent.SelectedValue = Session.AssociatedStudentId.Value;
                    CmbStudent.IsEnabled = false; // Учень бачить лише свій
                }
            }
        }

        private void CmbStudent_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CmbStudent.SelectedValue == null) return;
            int studentId = (int)CmbStudent.SelectedValue;

            using (var context = new SchoolDbContext())
            {
                var grades = context.Grades
                    .Include(g => g.Subject)
                    .Where(g => g.StudentId == studentId)
                    .ToList();

                var report = grades.GroupBy(g => g.Subject.SubjectName)
                    .Select(g => new {
                        Предмет = g.Key,
                        Кількість_Оцінок = g.Count(),
                        Середній_Бал = Math.Round(g.Average(x => x.Value), 2)
                    }).ToList();

                ReportGrid.ItemsSource = report;
            }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
