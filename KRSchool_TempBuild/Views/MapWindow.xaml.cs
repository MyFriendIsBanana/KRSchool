using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using KRSCHOOL.Models;
using Microsoft.EntityFrameworkCore;

namespace KRSCHOOL
{
    public partial class MapWindow : Window
    {
        private SchoolDbContext _context;

        public MapWindow()
        {
            InitializeComponent();
            _context = new SchoolDbContext();
        }

        private void Room_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is Rectangle rect)
            {
                string roomName = rect.Tag.ToString();
                CheckRoomStatus(roomName);

                // Візуальний ефект вибору (скидаємо на обох поверхах)
                ClearSelection(CanvasF1);
                ClearSelection(CanvasF2);
                
                rect.Stroke = Brushes.White;
                rect.StrokeThickness = 3;
            }
        }

        private void ClearSelection(System.Windows.Controls.Canvas canvas)
        {
            foreach (var child in canvas.Children)
                if (child is Rectangle r) r.Stroke = null;
        }

        private void CheckRoomStatus(string roomName)
        {
            // Імітація реального часу (зараз 2 урок, Понеділок)
            int currentDay = (int)DateTime.Now.DayOfWeek;
            if (currentDay == 0 || currentDay == 6) currentDay = 1; // Для демо беремо Понеділок якщо вихідні

            var lesson = _context.Schedules
                .Include(s => s.Subject)
                .Include(s => s.Class)
                .Include(s => s.Teacher)
                .FirstOrDefault(s => s.Room == roomName && s.DayOfWeek == currentDay);

            if (lesson != null)
            {
                TxtRoomInfo.Text = $"📍 {roomName}: Зараз іде {lesson.Subject.SubjectName} ({lesson.Class.ClassName})\nВчитель: {lesson.Teacher.LastName}";
                TxtRoomInfo.Foreground = (Brush)Application.Current.Resources["AppSuccessBrush"];
            }
            else
            {
                TxtRoomInfo.Text = $"📍 {roomName}: Кабінет зараз вільний";
                TxtRoomInfo.Foreground = (Brush)Application.Current.Resources["AppPrimaryBrush"];
            }
        }
    }
}
