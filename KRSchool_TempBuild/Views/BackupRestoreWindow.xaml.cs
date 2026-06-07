using System;
using Microsoft.Data.SqlClient;
using System.IO;
using System.Windows;
using KRSCHOOL.Models;

namespace KRSCHOOL.Views
{
    public partial class BackupRestoreWindow : Window
    {
        private string _backupFolder = @"C:\KRSchool_Backups";
        private string _backupFile = @"C:\KRSchool_Backups\SchoolDB_v2.bak";

        public BackupRestoreWindow()
        {
            InitializeComponent();
            if (!Directory.Exists(_backupFolder))
            {
                Directory.CreateDirectory(_backupFolder);
            }
        }

        private void BtnBackup_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (var conn = new SqlConnection("Server=.\\SQLEXPRESS;Database=master;Trusted_Connection=True;"))
                {
                    conn.Open();
                    string query = $"BACKUP DATABASE [SchoolDB_v2] TO DISK = '{_backupFile}' WITH FORMAT, MEDIANAME = 'SQLServerBackups', NAME = 'Full Backup of SchoolDB_v2';";
                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show($"Резервну копію успішно створено за адресою:\n{_backupFile}", "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка при створенні бекапу: {ex.Message}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnVerify_Click(object sender, RoutedEventArgs e)
        {
            if (!File.Exists(_backupFile))
            {
                MessageBox.Show("Файл бекапу не знайдено. Спочатку створіть резервну копію.", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try 
            {
                 using (var conn = new SqlConnection("Server=.\\SQLEXPRESS;Database=master;Trusted_Connection=True;"))
                 {
                     conn.Open();
                     string dropQuery = @"
                         IF DB_ID('SchoolDB_v2_Test') IS NOT NULL 
                         BEGIN
                             ALTER DATABASE [SchoolDB_v2_Test] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                             DROP DATABASE [SchoolDB_v2_Test];
                         END";
                     using (var cmdDrop = new SqlCommand(dropQuery, conn)) { cmdDrop.ExecuteNonQuery(); }

                     string dbFilesQuery = $@"
                         RESTORE DATABASE [SchoolDB_v2_Test] 
                         FROM DISK = '{_backupFile}' 
                         WITH MOVE 'SchoolDB_v2' TO '{_backupFolder}\SchoolDB_v2_Test.mdf',
                         MOVE 'SchoolDB_v2_log' TO '{_backupFolder}\SchoolDB_v2_Test_log.ldf',
                         REPLACE;";
                     using (var cmdRestore = new SqlCommand(dbFilesQuery, conn)) { cmdRestore.ExecuteNonQuery(); }
                 }
                 MessageBox.Show($"Тестову базу SchoolDB_v2_Test успішно створено!\nФайли: {_backupFolder}\nВідкрийте SSMS.", "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
            } 
            catch(Exception fallbackEx) 
            {
                 MessageBox.Show($"Помилка при розгортанні тестової бази: {fallbackEx.Message}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnRestore_Click(object sender, RoutedEventArgs e)
        {
            if (!File.Exists(_backupFile))
            {
                MessageBox.Show("Файл бекапу не знайдено.", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show("УВАГА! Це повністю перезапише поточну базу SchoolDB_v2!\nВи впевнені?", "Підтвердження", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    using (var conn = new SqlConnection("Server=.\\SQLEXPRESS;Database=master;Trusted_Connection=True;"))
                    {
                        conn.Open();
                        string dropQuery = @"
                            ALTER DATABASE [SchoolDB_v2] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                            RESTORE DATABASE [SchoolDB_v2] FROM DISK = '" + _backupFile + @"' WITH REPLACE;
                            ALTER DATABASE [SchoolDB_v2] SET MULTI_USER;";
                        using (var cmd = new SqlCommand(dropQuery, conn))
                        {
                            cmd.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("Базу даних SchoolDB_v2 успішно відновлено!", "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Помилка відновлення: {ex.Message}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
