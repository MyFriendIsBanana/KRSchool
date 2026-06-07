using System.Windows;
using KRSCHOOL.Models;
using System.Linq;

namespace KRSCHOOL
{
    public partial class ParentEditWindow : Window
    {
        private Parent _parent;
        private SchoolDbContext _context;

        public ParentEditWindow(Parent parent)
        {
            InitializeComponent();
            _parent = parent;
            _context = new SchoolDbContext();
            LoadData();
        }

        private void LoadData()
        {
            TxtFirstName.Text = _parent.FirstName;
            TxtLastName.Text = _parent.LastName;
            TxtPhone.Text = _parent.Phone;
            TxtTelegram.Text = _parent.TelegramUsername;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtFirstName.Text) || string.IsNullOrWhiteSpace(TxtLastName.Text))
            {
                MessageBox.Show("Ім'я та Прізвище є обов'язковими!");
                return;
            }

            _parent.FirstName = TxtFirstName.Text;
            _parent.LastName = TxtLastName.Text;
            _parent.Phone = TxtPhone.Text;
            _parent.TelegramUsername = TxtTelegram.Text?.Replace("@", "");

            if (_parent.ParentId == 0)
            {
                _context.Parents.Add(_parent);
            }
            else
            {
                var existing = _context.Parents.Find(_parent.ParentId);
                if (existing != null)
                {
                    existing.FirstName = _parent.FirstName;
                    existing.LastName = _parent.LastName;
                    existing.Phone = _parent.Phone;
                    existing.TelegramUsername = _parent.TelegramUsername;
                    _context.Parents.Update(existing);
                }
            }

            _context.SaveChanges();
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
