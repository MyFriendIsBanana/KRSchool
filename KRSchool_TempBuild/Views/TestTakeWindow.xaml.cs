using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using KRSCHOOL.Models;
using System.Collections.Generic;

namespace KRSCHOOL
{
    public partial class TestTakeWindow : Window
    {
        private int _testId;
        private SchoolDbContext _context;
        private List<TestQuestion> _questions;
        private Dictionary<int, List<RadioButton>> _questionRadios = new Dictionary<int, List<RadioButton>>();

        public TestTakeWindow(int testId)
        {
            InitializeComponent();
            _testId = testId;
            _context = new SchoolDbContext();
            
            LoadTest();
        }

        private void LoadTest()
        {
            var test = _context.Tests.Find(_testId);
            if (test == null) return;

            TxtTestTitle.Text = test.Title;

            _questions = _context.TestQuestions.Where(q => q.TestId == _testId).ToList();

            var rnd = new Random();

            foreach (var q in _questions)
            {
                var qPanel = new StackPanel { Margin = new Thickness(0, 10, 0, 20) };
                var qText = new TextBlock { Text = q.QuestionText, FontWeight = FontWeights.SemiBold, FontSize = 16, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0,0,0,10) };
                qPanel.Children.Add(qText);

                var options = _context.TestOptions.Where(o => o.QuestionId == q.QuestionId).ToList();
                // Shuffle options
                options = options.OrderBy(x => rnd.Next()).ToList();

                var radios = new List<RadioButton>();
                foreach (var opt in options)
                {
                    var rb = new RadioButton 
                    { 
                        Content = opt.OptionText, 
                        Tag = opt.IsCorrect, // Store correctness
                        Margin = new Thickness(10, 5, 0, 5),
                        GroupName = "Q_" + q.QuestionId
                    };
                    radios.Add(rb);
                    qPanel.Children.Add(rb);
                }

                _questionRadios.Add(q.QuestionId, radios);
                QuestionsPanel.Children.Add(qPanel);
            }
        }

        private void BtnSubmit_Click(object sender, RoutedEventArgs e)
        {
            int correctCount = 0;
            foreach (var kvp in _questionRadios)
            {
                var selectedRb = kvp.Value.FirstOrDefault(r => r.IsChecked == true);
                if (selectedRb != null && (bool)selectedRb.Tag == true)
                {
                    correctCount++;
                }
            }

            int totalQuestions = _questions.Count;
            if (totalQuestions == 0) return;

            double score = (double)correctCount / totalQuestions * 12.0;
            int finalGrade = (int)Math.Round(score);

            MessageBox.Show($"Ви завершили тест!\nПравильних відповідей: {correctCount} з {totalQuestions}\nОцінка: {finalGrade}", "Результат", MessageBoxButton.OK, MessageBoxImage.Information);

            // Save Grade to DB
            var currentUser = _context.Users.FirstOrDefault(u => u.Username == Session.CurrentUsername);
            var student = _context.Students.FirstOrDefault(s => s.UserId == currentUser.UserId);
            var test = _context.Tests.Find(_testId);

            if (student != null && test != null)
            {
                var grade = new Grade
                {
                    StudentId = student.StudentId,
                    SubjectId = test.SubjectId,
                    TeacherId = test.TeacherId,
                    Date = DateOnly.FromDateTime(DateTime.Now),
                    Value = finalGrade,
                    GradeType = "Тематична"
                };
                _context.Grades.Add(grade);
                _context.SaveChanges();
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
