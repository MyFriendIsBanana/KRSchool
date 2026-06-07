using System.Windows;
using System.Windows.Controls;
using System.Threading.Tasks;

namespace KRSCHOOL.Helpers
{
    public static class NotificationHelper
    {
        public static void ShowToast(string title, string message)
        {
            // У реальному додатку тут був би Microsoft.Toolkit.Uwp.Notifications
            // Для демонстрації ми використаємо стилізований MessageBox або власне вікно.
            // Але оскільки нам потрібен "Вау-ефект", я створю маленьке вікно-повідомлення.
            
            Application.Current.Dispatcher.Invoke(() => {
                var toast = new Window
                {
                    Title = title,
                    Content = new TextBlock { 
                        Text = message, 
                        TextWrapping = TextWrapping.Wrap, 
                        Margin = new Thickness(20),
                        FontSize = 14,
                        Foreground = (System.Windows.Media.Brush)Application.Current.Resources["AppTextBrush"]
                    },
                    Width = 300,
                    Height = 100,
                    WindowStyle = WindowStyle.None,
                    AllowsTransparency = true,
                    Background = (System.Windows.Media.Brush)Application.Current.Resources["AppSurfaceBrush"],
                    BorderBrush = (System.Windows.Media.Brush)Application.Current.Resources["AppPrimaryBrush"],
                    BorderThickness = new Thickness(2),
                    Topmost = true,
                    ShowInTaskbar = false,
                    WindowStartupLocation = WindowStartupLocation.Manual,
                    Left = SystemParameters.WorkArea.Width - 310,
                    Top = SystemParameters.WorkArea.Height - 110
                };

                toast.Show();
                
                // Автоматичне закриття через 3 секунди
                Task.Delay(3000).ContinueWith(_ => Application.Current.Dispatcher.Invoke(() => toast.Close()));
            });
        }
        public static async Task SendTelegramAlertAsync(string chatId, string message)
        {
            await TelegramBotService.SendMessageAsync(chatId, "⚠️ *ШКІЛЬНЕ СПОВІЩЕННЯ*\n\n" + message);
        }
    }
}
