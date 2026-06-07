using System;
using System.Linq;
using System.Windows;
using KRSCHOOL.Models;
using System.Collections.Generic;

namespace KRSCHOOL
{
    public partial class TestEditWindow : Window
    {
        private Test _test;
        private SchoolDbContext _context;

        public TestEditWindow(Test test)
        {
            InitializeComponent();
            _test = test;
            _context = new SchoolDbContext();
            
            CmbSubject.ItemsSource = _context.Subjects.ToList();

            if (_test.TestId != 0)
            {
                TxtTitle.Text = _test.Title;
                CmbSubject.SelectedValue = _test.SubjectId;
                
                var questions = _context.TestQuestions.Where(q => q.TestId == _test.TestId).ToList();
                string qText = "";
                foreach(var q in questions)
                {
                    var options = _context.TestOptions.Where(o => o.QuestionId == q.QuestionId).OrderByDescending(o => o.IsCorrect).Select(o => o.OptionText).ToList();
                    qText += $"{q.QuestionText} | {string.Join(" | ", options)}\n";
                }
                TxtQuestions.Text = qText.TrimEnd();
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtTitle.Text) || CmbSubject.SelectedValue == null)
            {
                MessageBox.Show("Введіть назву та оберіть предмет!");
                return;
            }

            var currentUserId = _context.Users.FirstOrDefault(u => u.Username == Session.CurrentUsername)?.UserId;
            var currentTeacher = _context.Teachers.FirstOrDefault(t => t.UserId == currentUserId);
            
            if (currentTeacher == null) {
                MessageBox.Show("Тільки вчителі можуть створювати тести!");
                return;
            }

            _test.Title = TxtTitle.Text.Trim();
            _test.SubjectId = (int)CmbSubject.SelectedValue;
            _test.TeacherId = currentTeacher.TeacherId;

            if (_test.TestId == 0)
            {
                _context.Tests.Add(_test);
                _context.SaveChanges();
            }
            else
            {
                _context.Tests.Update(_test);
                
                // Clear old questions
                var oldQ = _context.TestQuestions.Where(q => q.TestId == _test.TestId).ToList();
                _context.TestQuestions.RemoveRange(oldQ);
                _context.SaveChanges();
            }

            // Parse questions
            string[] lines = TxtQuestions.Text.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            foreach(var line in lines)
            {
                string[] parts = line.Split('|', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 2)
                {
                    var q = new TestQuestion { TestId = _test.TestId, QuestionText = parts[0] };
                    _context.TestQuestions.Add(q);
                    _context.SaveChanges();

                    for (int i = 1; i < parts.Length; i++)
                    {
                        var opt = new TestOption { QuestionId = q.QuestionId, OptionText = parts[i], IsCorrect = (i == 1) };
                        _context.TestOptions.Add(opt);
                    }
                    _context.SaveChanges();
                }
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
