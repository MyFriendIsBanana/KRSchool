using System.Windows;
using System.Windows.Input;
using System.Windows.Controls;

namespace KRSCHOOL.Views
{
    public partial class SchoolMapWindow : Window
    {
        private Point _dragStartPoint;
        private bool _isDragging;

        public SchoolMapWindow()
        {
            InitializeComponent();
        }

        private void MapCanvas_MouseWheel(object sender, MouseWheelEventArgs e)
        {
            var pos = e.GetPosition(MapCanvas);
            double zoom = e.Delta > 0 ? 1.1 : 0.9;
            
            var mat = MapTransform.Matrix;
            mat.ScaleAtPrepend(zoom, zoom, pos.X, pos.Y);
            MapTransform.Matrix = mat;
        }

        private void MapCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            _dragStartPoint = e.GetPosition(this);
            _isDragging = true;
            MapCanvas.CaptureMouse();
        }

        private void MapCanvas_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            _isDragging = false;
            MapCanvas.ReleaseMouseCapture();
        }

        private void MapCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (_isDragging)
            {
                var pos = e.GetPosition(this);
                var diff = pos - _dragStartPoint;
                
                var mat = MapTransform.Matrix;
                mat.Translate(diff.X, diff.Y);
                MapTransform.Matrix = mat;
                
                _dragStartPoint = pos;
            }
        }

        private void Room_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border border && border.Tag != null)
            {
                string roomName = border.Tag.ToString();
                MessageBox.Show($"Ви обрали: {roomName}\n\nТут можна додати детальну інформацію про цей кабінет (розклад, відповідального вчителя, тощо).", "Інформація про кабінет", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}
