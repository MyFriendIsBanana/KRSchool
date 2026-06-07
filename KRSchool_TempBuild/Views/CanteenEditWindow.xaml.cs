using System.Windows;
using KRSCHOOL.Models;

namespace KRSCHOOL
{
    public partial class CanteenEditWindow : Window
    {
        private CanteenDish _dish;
        public CanteenEditWindow(CanteenDish dish)
        {
            InitializeComponent();
            _dish = dish;
            TxtName.Text = _dish.Name;
            TxtPrice.Text = _dish.Price.ToString();
            TxtCalories.Text = _dish.Calories.ToString();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            _dish.Name = TxtName.Text;
            if (decimal.TryParse(TxtPrice.Text, out decimal price)) _dish.Price = price;
            if (int.TryParse(TxtCalories.Text, out int cal)) _dish.Calories = cal;

            using (var db = new SchoolDbContext())
            {
                if (_dish.DishId == 0) db.CanteenDishes.Add(_dish);
                else db.CanteenDishes.Update(_dish);
                db.SaveChanges();
            }
            DialogResult = true;
        }
    }
}
