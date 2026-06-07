using System.Linq;
using System.Windows;
using KRSCHOOL.Models;

namespace KRSCHOOL
{
    public partial class ClubEditWindow : Window
    {
        private Club _club;
        public ClubEditWindow(Club club)
        {
            InitializeComponent();
            _club = club;
            using (var db = new SchoolDbContext())
            {
                CmbTeacher.ItemsSource = db.Teachers.Select(t => new { t.TeacherId, FullName = t.LastName + " " + t.FirstName }).ToList();
            }
            TxtName.Text = _club.ClubName;
            CmbTeacher.SelectedValue = _club.TeacherId;
            TxtDesc.Text = _club.Description;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            _club.ClubName = TxtName.Text;
            if (CmbTeacher.SelectedValue != null) _club.TeacherId = (int)CmbTeacher.SelectedValue;
            _club.Description = TxtDesc.Text;

            using (var db = new SchoolDbContext())
            {
                if (_club.ClubId == 0) db.Clubs.Add(_club);
                else db.Clubs.Update(_club);
                db.SaveChanges();
            }
            DialogResult = true;
        }
    }
}
