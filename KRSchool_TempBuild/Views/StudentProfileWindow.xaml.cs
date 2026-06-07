using System;
using System.Linq;
using System.Windows;
using System.Collections.Generic;
using System.Windows.Media;
using KRSCHOOL.Models;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using Microsoft.EntityFrameworkCore;

namespace KRSCHOOL
{
    public partial class StudentProfileWindow : Window
    {
        private SchoolDbContext _context;

        public StudentProfileWindow()
        {
            InitializeComponent();
            _context = new SchoolDbContext();
            
            CmbStudent.ItemsSource = _context.Students.Include(s => s.Class).ToList();
            CmbStudent.DisplayMemberPath = "LastName";
            CmbStudent.SelectedValuePath = "StudentId";
        }

        private void CmbStudent_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (CmbStudent.SelectedValue == null) return;
            int studentId = (int)CmbStudent.SelectedValue;

            LoadCharts(studentId);
            UpdateBadges(studentId);
        }

        private void LoadCharts(int studentId)
        {
            var grades = _context.Grades.Include(g => g.Subject)
                .Where(g => g.StudentId == studentId)
                .ToList();

            if (!grades.Any())
            {
                ChartAvgGrades.Series = new ISeries[0];
                ChartTrend.Series = new ISeries[0];
                return;
            }

            // --- Bar Chart (Середній бал по предметах) ---
            var subjectAverages = grades.GroupBy(g => g.Subject.SubjectName)
                .Select(group => new { Subject = group.Key, Avg = group.Average(g => g.Value) })
                .ToList();

            ChartAvgGrades.Series = new ISeries[]
            {
                new ColumnSeries<double>
                {
                    Values = subjectAverages.Select(x => x.Avg).ToArray(),
                    Fill = new SolidColorPaint(SKColors.CornflowerBlue)
                }
            };
            ChartAvgGrades.XAxes = new Axis[] { new Axis { Labels = subjectAverages.Select(x => x.Subject).ToArray() } };
            ChartAvgGrades.YAxes = new Axis[] { new Axis { MinLimit = 1, MaxLimit = 12 } };

            // --- Line Chart (Динаміка успішності за часом) ---
            var trend = grades.GroupBy(g => g.Date)
                .OrderBy(g => g.Key)
                .Select(group => new { Date = group.Key.ToString("dd.MM"), Avg = group.Average(g => g.Value) })
                .ToList();

            ChartTrend.Series = new ISeries[]
            {
                new LineSeries<double>
                {
                    Values = trend.Select(x => x.Avg).ToArray(),
                    Fill = null,
                    Stroke = new SolidColorPaint(SKColors.MediumPurple) { StrokeThickness = 3 },
                    GeometryFill = new SolidColorPaint(SKColors.MediumPurple),
                    GeometryStroke = new SolidColorPaint(SKColors.White) { StrokeThickness = 2 }
                }
            };
            ChartTrend.XAxes = new Axis[] { new Axis { Labels = trend.Select(x => x.Date).ToArray() } };
            ChartTrend.YAxes = new Axis[] { new Axis { MinLimit = 1, MaxLimit = 12 } };
        }

        private void UpdateBadges(int studentId)
        {
            BadgePanel.Children.Clear();
            var grades = _context.Grades.Where(g => g.StudentId == studentId).ToList();
            if (grades.Any() && grades.Average(g => (double)g.Value) >= 10)
            {
                AddBadge("🏆", "Відмінник", "Середній бал >= 10");
            }

            var attendance = _context.Attendances.Where(a => a.StudentId == studentId).ToList();
            if (attendance.Any() && (double)attendance.Count(a => a.Status == "Присутній") / attendance.Count >= 0.9)
            {
                AddBadge("⏰", "Дисципліна", "Відвідуваність >= 90%");
            }
        }

        private void AddBadge(string icon, string title, string tooltip)
        {
            var border = new System.Windows.Controls.Border {
                Background = (Brush)Application.Current.Resources["AppSurfaceBrush"],
                CornerRadius = new CornerRadius(15),
                Padding = new Thickness(10,5,10,5),
                Margin = new Thickness(5,0,5,0),
                BorderBrush = (Brush)Application.Current.Resources["AppPrimaryBrush"],
                BorderThickness = new Thickness(1),
                ToolTip = tooltip
            };
            border.Child = new System.Windows.Controls.TextBlock { Text = $"{icon} {title}", FontWeight = FontWeights.Bold, Foreground = (Brush)Application.Current.Resources["AppTextBrush"] };
            BadgePanel.Children.Add(border);
        }
    }
}
