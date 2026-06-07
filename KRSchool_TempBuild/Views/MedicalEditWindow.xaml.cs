using System;
using System.Linq;
using System.Windows;
using KRSCHOOL.Models;

namespace KRSCHOOL
{
    public partial class MedicalEditWindow : Window
    {
        private MedicalRecord _record;
        public MedicalEditWindow(MedicalRecord record)
        {
            InitializeComponent();
            _record = record;
            using (var db = new SchoolDbContext())
            {
                CmbStudent.ItemsSource = db.Students.Select(s => new { s.StudentId, FullName = s.LastName + " " + s.FirstName }).ToList();
            }
            CmbStudent.SelectedValue = _record.StudentId;
            TxtBlood.Text = _record.BloodType;
            TxtAllergies.Text = _record.Allergies;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (CmbStudent.SelectedValue == null) { MessageBox.Show("Оберіть учня!"); return; }
            _record.StudentId = (int)CmbStudent.SelectedValue;
            _record.BloodType = TxtBlood.Text;
            _record.Allergies = TxtAllergies.Text;
            _record.LastCheckup = DateTime.Now;

            using (var db = new SchoolDbContext())
            {
                if (_record.RecordId == 0) db.MedicalRecords.Add(_record);
                else db.MedicalRecords.Update(_record);
                db.SaveChanges();
            }
            DialogResult = true;
        }
    }
}
