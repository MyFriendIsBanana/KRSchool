using System.Windows;
using KRSCHOOL.Models;

namespace KRSCHOOL
{
    public partial class SubjectEditWindow : Window
    {
        private Subject _subject;
        private bool _isNew;

        public SubjectEditWindow(Subject subject)
        {
            InitializeComponent();
            _subject = subject;
            _isNew = subject.SubjectId == 0;

            if (!_isNew)
            {
                TxtSubjectName.Text = _subject.SubjectName;
            }
        }

        private void Window_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e) { if (e.ChangedButton == System.Windows.Input.MouseButton.Left) this.DragMove(); }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtSubjectName.Text))
            {
                MessageBox.Show("Введіть назву предмета!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var context = new SchoolDbContext())
            {
                if (!_isNew) context.Subjects.Attach(_subject);
                
                _subject.SubjectName = TxtSubjectName.Text.Trim();

                if (_isNew) context.Subjects.Add(_subject);
                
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

