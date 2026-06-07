using System;
using System.Linq;
using System.Windows;
using KRSCHOOL.Models;

namespace KRSCHOOL
{
    public partial class PaymentEditWindow : Window
    {
        private Payment _payment;
        private SchoolDbContext _context;

        public PaymentEditWindow(Payment payment)
        {
            InitializeComponent();
            _payment = payment;
            _context = new SchoolDbContext();
            
            CmbParent.ItemsSource = _context.Parents.ToList();
            CmbParent.DisplayMemberPath = "LastName";
            CmbParent.SelectedValuePath = "ParentId";

            if (_payment.PaymentId > 0)
            {
                CmbParent.SelectedValue = _payment.ParentId;
                TxtAmount.Text = _payment.Amount.ToString();
                DpDate.SelectedDate = _payment.DatePaid;
                TxtDescription.Text = _payment.Description;
            }
            else DpDate.SelectedDate = DateTime.Now;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (CmbParent.SelectedValue == null) { MessageBox.Show("Оберіть батька!"); return; }

            if (_payment.PaymentId == 0) _context.Payments.Add(_payment);
            else _context.Payments.Update(_payment);

            _payment.ParentId = (int)CmbParent.SelectedValue;
            decimal.TryParse(TxtAmount.Text, out decimal amt);
            _payment.Amount = amt;
            _payment.DatePaid = DpDate.SelectedDate ?? DateTime.Now;
            _payment.Description = TxtDescription.Text;

            _context.SaveChanges();
            KRSCHOOL.Helpers.AuditHelper.LogAction(_payment.PaymentId == 0 ? "Створення" : "Оновлення", $"Платіж: {_payment.Amount} грн");
            DialogResult = true;
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e) => Close();
    }
}
