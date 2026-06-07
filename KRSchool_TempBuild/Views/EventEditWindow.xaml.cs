using System;
using System.Windows;
using KRSCHOOL.Models;

namespace KRSCHOOL
{
    public partial class EventEditWindow : Window
    {
        private SchoolEvent _event;
        public EventEditWindow(SchoolEvent ev)
        {
            InitializeComponent();
            _event = ev;
            TxtTitle.Text = _event.Title;
            DpDate.SelectedDate = _event.EventDate == default ? DateTime.Now : _event.EventDate;
            TxtLocation.Text = _event.Location;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            _event.Title = TxtTitle.Text;
            _event.EventDate = DpDate.SelectedDate ?? DateTime.Now;
            _event.Location = TxtLocation.Text;

            using (var db = new SchoolDbContext())
            {
                if (_event.EventId == 0) db.SchoolEvents.Add(_event);
                else db.SchoolEvents.Update(_event);
                db.SaveChanges();
            }
            DialogResult = true;
        }
    }
}
