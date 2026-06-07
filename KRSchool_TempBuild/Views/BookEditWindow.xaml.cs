using System.Windows;
using KRSCHOOL.Models;

namespace KRSCHOOL
{
    public partial class BookEditWindow : Window
    {
        private Book _book;
        private SchoolDbContext _context;

        public BookEditWindow(Book book)
        {
            InitializeComponent();
            _book = book;
            _context = new SchoolDbContext();

            if (_book.BookId > 0)
            {
                TxtTitle.Text = _book.Title;
                TxtAuthor.Text = _book.Author;
                TxtISBN.Text = _book.ISBN;
                TxtTotal.Text = _book.TotalCopies.ToString();
                TxtAvailable.Text = _book.AvailableCopies.ToString();
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (_book.BookId == 0) _context.Books.Add(_book);
            else _context.Books.Update(_book);

            _book.Title = TxtTitle.Text;
            _book.Author = TxtAuthor.Text;
            _book.ISBN = TxtISBN.Text;
            int.TryParse(TxtTotal.Text, out int total);
            int.TryParse(TxtAvailable.Text, out int avail);
            _book.TotalCopies = total;
            _book.AvailableCopies = avail;

            _context.SaveChanges();
            KRSCHOOL.Helpers.AuditHelper.LogAction(_book.BookId == 0 ? "Створення" : "Оновлення", $"Книга: {_book.Title}");
            DialogResult = true;
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e) => Close();
    }
}
