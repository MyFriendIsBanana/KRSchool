using System;
using System.Windows;
using System.Windows.Media.Imaging;
using QRCoder;
using System.IO;

namespace KRSCHOOL
{
    public partial class QRWindow : Window
    {
        public QRWindow(string data, string info)
        {
            InitializeComponent();
            TxtInfo.Text = info;
            try
            {
                GenerateQR(data);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка генерації QR: " + ex.Message + "\n" + ex.StackTrace);
            }
        }

        private void GenerateQR(string data)
        {
            using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
            {
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(data, QRCodeGenerator.ECCLevel.Q);
                // PngByteQRCode is safer as it doesn't rely on System.Drawing.Bitmap
                using (PngByteQRCode qrCode = new PngByteQRCode(qrCodeData))
                {
                    byte[] qrCodeAsPngByteArr = qrCode.GetGraphic(20);
                    ImgQR.Source = LoadImage(qrCodeAsPngByteArr);
                }
            }
        }

        private static BitmapImage LoadImage(byte[] imageData)
        {
            if (imageData == null || imageData.Length == 0) return null;
            var image = new BitmapImage();
            using (var mem = new MemoryStream(imageData))
            {
                mem.Position = 0;
                image.BeginInit();
                image.CreateOptions = BitmapCreateOptions.PreservePixelFormat;
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.UriSource = null;
                image.StreamSource = mem;
                image.EndInit();
            }
            image.Freeze();
            return image;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Window_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (e.ChangedButton == System.Windows.Input.MouseButton.Left)
                this.DragMove();
        }
    }
}
