using System;
using System.IO;
using System.Security.Cryptography;
using System.Windows;

namespace KRSCHOOL.Views
{
    public partial class EncryptionSettingsWindow : Window
    {
        private const string KeyFilePath = "encryption_key.bin";

        public EncryptionSettingsWindow()
        {
            InitializeComponent();
            CheckKeyStatus();
        }

        private void CheckKeyStatus()
        {
            if (File.Exists(KeyFilePath))
            {
                TxtStatus.Text = "Ключ знайдено. Шифрування активне.";
                TxtStatus.Foreground = System.Windows.Media.Brushes.MediumSeaGreen;
            }
            else
            {
                TxtStatus.Text = "Ключ відсутній. Дані можуть бути вразливими!";
                TxtStatus.Foreground = System.Windows.Media.Brushes.IndianRed;
            }
        }

        private void BtnGenerateKey_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Ви впевнені, що хочете згенерувати новий ключ? Це може призвести до втрати доступу до старих зашифрованих даних, якщо вони не будуть розшифровані старим ключем.", "Попередження", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                try
                {
                    byte[] key = new byte[32];
                    using (var rng = RandomNumberGenerator.Create())
                    {
                        rng.GetBytes(key);
                    }
                    File.WriteAllBytes(KeyFilePath, key);
                    MessageBox.Show("Новий ключ успішно згенеровано та збережено!", "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
                    CheckKeyStatus();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка при генерації ключа: " + ex.Message, "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
