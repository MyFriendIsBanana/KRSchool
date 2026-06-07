using System.Windows;
using KRSCHOOL.Models;

namespace KRSCHOOL
{
    public partial class EquipmentEditWindow : Window
    {
        private Equipment _equipment;
        public EquipmentEditWindow(Equipment equipment)
        {
            InitializeComponent();
            _equipment = equipment;
            TxtName.Text = _equipment.Name;
            TxtInv.Text = _equipment.InventoryNumber;
            TxtRoom.Text = _equipment.RoomNumber?.ToString();
            ChkCondition.IsChecked = _equipment.IsInGoodCondition;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            _equipment.Name = TxtName.Text;
            _equipment.InventoryNumber = TxtInv.Text;
            if (int.TryParse(TxtRoom.Text, out int room)) _equipment.RoomNumber = room;
            _equipment.IsInGoodCondition = ChkCondition.IsChecked == true;

            using (var db = new SchoolDbContext())
            {
                if (_equipment.EquipmentId == 0) db.Equipments.Add(_equipment);
                else db.Equipments.Update(_equipment);
                db.SaveChanges();
            }
            DialogResult = true;
        }
    }
}
