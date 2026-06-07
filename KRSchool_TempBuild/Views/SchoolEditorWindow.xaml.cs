using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using KRSCHOOL.Models;

namespace KRSCHOOL.Views
{
    public partial class SchoolEditorWindow : Window
    {
        private SchoolDbContext _context;
        private Cabinet _selectedCabinet;

        public SchoolEditorWindow()
        {
            InitializeComponent();
            _context = new SchoolDbContext();
            LoadCabinets();
        }

        private void LoadCabinets()
        {
            LstCabinets.ItemsSource = _context.Cabinets.ToList();
        }

        private void LstCabinets_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (LstCabinets.SelectedItem is Cabinet cabinet)
            {
                _selectedCabinet = cabinet;
                TxtName.Text = cabinet.Name;
                TxtType.Text = cabinet.Type;
                TxtCapacity.Text = cabinet.Capacity.ToString();
            }
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            _selectedCabinet = null;
            LstCabinets.SelectedItem = null;
            TxtName.Text = "";
            TxtType.Text = "Клас";
            TxtCapacity.Text = "30";
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtName.Text))
            {
                MessageBox.Show("Введіть назву кабінету!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int capacity = 30;
            if (!int.TryParse(TxtCapacity.Text, out capacity))
            {
                MessageBox.Show("Некоректна місткість!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_selectedCabinet == null)
            {
                var newCabinet = new Cabinet
                {
                    Name = TxtName.Text,
                    Type = TxtType.Text,
                    Capacity = capacity
                };
                _context.Cabinets.Add(newCabinet);
            }
            else
            {
                _selectedCabinet.Name = TxtName.Text;
                _selectedCabinet.Type = TxtType.Text;
                _selectedCabinet.Capacity = capacity;
                _context.Cabinets.Update(_selectedCabinet);
            }

            try
            {
                _context.SaveChanges();
                LoadCabinets();
                BtnClear_Click(null, null);
                MessageBox.Show("Дані успішно збережено!", "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка збереження: " + ex.Message, "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedCabinet != null)
            {
                if (MessageBox.Show($"Ви дійсно хочете видалити кабінет {_selectedCabinet.Name}?", "Підтвердження", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    _context.Cabinets.Remove(_selectedCabinet);
                    _context.SaveChanges();
                    LoadCabinets();
                    BtnClear_Click(null, null);
                }
            }
        }
    }
}
