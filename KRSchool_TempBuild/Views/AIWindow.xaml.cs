using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using KRSCHOOL.Models;

namespace KRSCHOOL
{
    public partial class AIWindow : Window
    {
        private List<QuestionStub> _generatedQuestions = new List<QuestionStub>();

        public AIWindow()
        {
            InitializeComponent();
        }

        private async void BtnGenerate_Click(object sender, RoutedEventArgs e)
        {
            string topic = TxtTopic.Text.Trim();
            if (string.IsNullOrEmpty(topic)) { MessageBox.Show("Введіть тему!"); return; }

            BtnSave.IsEnabled = false;
            TxtStatus.Text = "🤖 ШІ аналізує тему та генерує питання...";
            
            // Імітація роботи ШІ
            await Task.Delay(2000);

            _generatedQuestions = new List<QuestionStub>
            {
                new QuestionStub { Question = $"Що є основою вивчення теми '{topic}'?", CorrectAnswer = "Визначення термінів" },
                new QuestionStub { Question = $"Який головний закон діє в межах '{topic}'?", CorrectAnswer = "Закон збереження" },
                new QuestionStub { Question = $"Хто був основоположником теорії '{topic}'?", CorrectAnswer = "Відомий вчений" },
                new QuestionStub { Question = $"Який основний інструмент використовується в '{topic}'?", CorrectAnswer = "Аналіз даних" },
                new QuestionStub { Question = $"Де найчастіше застосовується '{topic}' на практиці?", CorrectAnswer = "У виробництві" }
            };

            GridPreview.ItemsSource = _generatedQuestions;
            TxtStatus.Text = "✅ Згенеровано 5 питань!";
            BtnSave.IsEnabled = true;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (var db = new SchoolDbContext())
                {
                    var subject = db.Subjects.FirstOrDefault() ?? new Subject { SubjectName = "Загальний" };
                    if (subject.SubjectId == 0) { db.Subjects.Add(subject); db.SaveChanges(); }

                    var teacher = db.Teachers.FirstOrDefault() ?? new Teacher { FirstName = "ШІ", LastName = "Асистент", UserId = db.Users.First().UserId };
                    if (teacher.TeacherId == 0) { db.Teachers.Add(teacher); db.SaveChanges(); }

                    var test = new Test
                    {
                        Title = $"Тест від ШІ: {TxtTopic.Text}",
                        SubjectId = subject.SubjectId,
                        TeacherId = teacher.TeacherId
                    };
                    db.Tests.Add(test);
                    db.SaveChanges();

                    foreach (var q in _generatedQuestions)
                    {
                        var question = new TestQuestion
                        {
                            TestId = test.TestId,
                            QuestionText = q.Question,
                            QuestionType = "SingleChoice",
                            Points = 2
                        };
                        db.TestQuestions.Add(question);
                        db.SaveChanges();

                        db.TestOptions.Add(new TestOption { QuestionId = question.QuestionId, OptionText = q.CorrectAnswer, IsCorrect = true });
                        db.TestOptions.Add(new TestOption { QuestionId = question.QuestionId, OptionText = "Неправильна відповідь А", IsCorrect = false });
                        db.TestOptions.Add(new TestOption { QuestionId = question.QuestionId, OptionText = "Неправильна відповідь Б", IsCorrect = false });
                    }
                    db.SaveChanges();
                }

                MessageBox.Show("Тест успішно збережено в загальний список тестів!");
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка при збереженні тесту: {ex.Message}\n\n{ex.InnerException?.Message}", "Критична помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public class QuestionStub
        {
            public string Question { get; set; }
            public string CorrectAnswer { get; set; }
        }
    }
}
