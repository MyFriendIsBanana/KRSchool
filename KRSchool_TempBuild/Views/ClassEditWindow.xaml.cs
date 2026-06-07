using System;
using System.Linq;
using System.Windows;
using KRSCHOOL.Models;

namespace KRSCHOOL
{
    public partial class ClassEditWindow : Window
    {
        private Class _classEntity;
        private bool _isNew;

        public ClassEditWindow(Class classEntity)
        {
            InitializeComponent();
            _classEntity = classEntity;
            _isNew = classEntity.ClassId == 0;

            using (var context = new SchoolDbContext())
            {
                var teachers = context.Teachers.Select(t => new { t.TeacherId, FullName = t.LastName + " " + t.FirstName }).ToList();
                CmbTeacher.ItemsSource = teachers;
                CmbTeacher.DisplayMemberPath = "FullName";
            }

            if (!_isNew)
            {
                TxtClassName.Text = _classEntity.ClassName;
                TxtEntryYear.Text = _classEntity.EntryYear.ToString();
                CmbTeacher.SelectedValue = _classEntity.ClassTeacherId;
            }
            else
            {
                TxtEntryYear.Text = DateTime.Now.Year.ToString();
            }
        }

        private void Window_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e) { if (e.ChangedButton == System.Windows.Input.MouseButton.Left) this.DragMove(); }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtClassName.Text) || !int.TryParse(TxtEntryYear.Text, out int year) || year < 1990 || year > 2050)
            {
                MessageBox.Show("�������� ��������� ����� �� г� (�� 1990 �� 2050)!", "�������", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var context = new SchoolDbContext())
            {
                if (!_isNew) context.Classes.Attach(_classEntity);
                
                _classEntity.ClassName = TxtClassName.Text.Trim();
                _classEntity.EntryYear = year;
                _classEntity.ClassTeacherId = CmbTeacher.SelectedValue != null ? (int?)CmbTeacher.SelectedValue : null;

                if (_isNew) context.Classes.Add(_classEntity);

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

