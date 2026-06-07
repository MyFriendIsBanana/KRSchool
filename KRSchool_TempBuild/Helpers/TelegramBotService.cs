using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using KRSCHOOL.Models;

namespace KRSCHOOL.Helpers
{
    public class TelegramBotService
    {
        private static TelegramBotClient _botClient;
        private static CancellationTokenSource _cts;

        public static void StartBot()
        {
            var botToken = "8550313742:AAGcGw9itmKBxeGSEXQ75gKI5Vpety3CL8s"; // Token provided by user
            _botClient = new TelegramBotClient(botToken);
            _cts = new CancellationTokenSource();

            var receiverOptions = new ReceiverOptions
            {
                AllowedUpdates = Array.Empty<UpdateType>() // receive all update types
            };

            _botClient.StartReceiving(
                updateHandler: HandleUpdateAsync,
                pollingErrorHandler: HandlePollingErrorAsync,
                receiverOptions: receiverOptions,
                cancellationToken: _cts.Token
            );
        }

        public static void StopBot()
        {
            _cts?.Cancel();
        }

        public static async Task SendMessageAsync(string chatIdStr, string message)
        {
            if (string.IsNullOrEmpty(chatIdStr)) return;

            if (long.TryParse(chatIdStr, out long chatId))
            {
                try
                {
                    await _botClient.SendTextMessageAsync(
                        chatId: chatId,
                        text: message,
                        cancellationToken: _cts.Token);
                }
                catch (Exception)
                {
                    // Ignore or log error
                }
            }
        }

        public static async Task<long?> GetChatIdByUsernameAsync(string username)
        {
            if (string.IsNullOrEmpty(username)) return null;
            using (var db = new SchoolDbContext())
            {
                var parent = db.Parents.FirstOrDefault(p => p.TelegramUsername != null && p.TelegramUsername.ToLower() == username.ToLower());
                if (parent != null && !string.IsNullOrEmpty(parent.TelegramChatId))
                {
                    if (long.TryParse(parent.TelegramChatId, out long chatId))
                    {
                        return chatId;
                    }
                }
            }
            return null;
        }

        // НОВИЙ МЕТОД: Викликайте його з програми після збереження прив'язки
        public static async Task NotifyUserLinkedFromAppAsync(string login)
        {
            using (var db = new SchoolDbContext())
            {
                // Спочатку шукаємо серед звичайних користувачів
                var user = db.Users.FirstOrDefault(u => u.Username == login);
                if (user != null && !string.IsNullOrEmpty(user.TelegramChatId))
                {
                    await SendMessageAsync(user.TelegramChatId, 
                        $"✅ Ваш акаунт **{login}** було успішно прив'язано адміністратором!\nТепер ви можете користуватися всім функціоналом бота.");
                    return;
                }

                // Якщо не знайшли, шукаємо серед батьків
                string parentLogin = login.StartsWith("@") ? login.Substring(1) : login;
                var parent = db.Parents.FirstOrDefault(p => p.TelegramUsername != null && p.TelegramUsername.ToLower() == parentLogin.ToLower());
                if (parent != null && !string.IsNullOrEmpty(parent.TelegramChatId))
                {
                    await SendMessageAsync(parent.TelegramChatId, 
                        $"✅ Ваш профіль (**{parent.LastName} {parent.FirstName}**) було успішно прив'язано адміністратором!\nТепер ви отримуватимете шкільні сповіщення сюди.");
                    return;
                }
            }
        }

        public static async Task SendDocumentAsync(long chatId, string filePath, string caption)
        {
            try
            {
                using var fileStream = new System.IO.FileStream(filePath, System.IO.FileMode.Open, System.IO.FileAccess.Read, System.IO.FileShare.Read);
                var inputFile = Telegram.Bot.Types.InputFile.FromStream(fileStream, System.IO.Path.GetFileName(filePath));
                await _botClient.SendDocumentAsync(
                    chatId: chatId,
                    document: inputFile,
                    caption: caption,
                    cancellationToken: _cts.Token);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show("Помилка Telegram: " + ex.Message);
            }
        }

        private static async Task HandleUpdateAsync(ITelegramBotClient botClient, Update update, CancellationToken cancellationToken)
        {
            if (update.Message is not { } message)
                return;

            long chatId = message.Chat.Id;
            string username = message.From?.Username;
            string firstName = message.From?.FirstName ?? "Користувач";

            // Keyboard Markup for mobile menu
            var replyKeyboardMarkup = new Telegram.Bot.Types.ReplyMarkups.ReplyKeyboardMarkup(new[]
            {
                new[] { new Telegram.Bot.Types.ReplyMarkups.KeyboardButton("📊 Мої оцінки"), new Telegram.Bot.Types.ReplyMarkups.KeyboardButton("📅 Розклад") },
                new[] { new Telegram.Bot.Types.ReplyMarkups.KeyboardButton("📞 Контакти школи"), new Telegram.Bot.Types.ReplyMarkups.KeyboardButton("ℹ️ Допомога") }
            })
            {
                ResizeKeyboard = true
            };

            // Auto-link if username or chatId matches
            using (var db = new SchoolDbContext())
            {
                bool linked = false;
                if (!string.IsNullOrEmpty(username))
                {
                    var parent = db.Parents.FirstOrDefault(p => p.TelegramUsername != null && p.TelegramUsername.ToLower() == username.ToLower() && string.IsNullOrEmpty(p.TelegramChatId));
                    if (parent != null) { parent.TelegramChatId = chatId.ToString(); linked = true; }
                }

                if (linked)
                {
                    db.SaveChanges();
                    await botClient.SendTextMessageAsync(chatId, $"👋 Вітаємо, {firstName}! Ваш акаунт автоматично прив'язано до системи.", replyMarkup: replyKeyboardMarkup, cancellationToken: cancellationToken);
                }
            }

            if (message.Text is not { } messageText)
                return;

            if (messageText.StartsWith("/start"))
            {
                var parts = messageText.Split(' ');
                if (parts.Length > 1)
                {
                    string action = parts[1];
                    if (action == "auth")
                    {
                        using (var db = new SchoolDbContext())
                        {
                            var u = db.Users.FirstOrDefault(x => x.TelegramChatId == chatId.ToString());
                            var p = db.Parents.FirstOrDefault(x => x.TelegramChatId == chatId.ToString());
                            
                            if (u != null || p != null) {
                                await botClient.SendTextMessageAsync(chatId, "✅ Авторизація успішна! Тепер ви можете переглядати свої дані на сайті.\n🔗 [Перейти до порталу](http://localhost:5500/index.html)", parseMode: Telegram.Bot.Types.Enums.ParseMode.Markdown, cancellationToken: cancellationToken);
                            } else {
                                await botClient.SendTextMessageAsync(chatId, "❌ Вас не знайдено в базі даних. Будь ласка, зверніться до адміністратора в школі, щоб ваш Telegram прив'язали до профілю.", cancellationToken: cancellationToken);
                            }
                        }
                        return;
                    }

                    string login = action;
                    using (var db = new SchoolDbContext())
                    {
                        var user = db.Users.FirstOrDefault(u => u.Username == login);
                        if (user != null)
                        {
                            user.TelegramChatId = chatId.ToString();
                            db.SaveChanges();
                            await botClient.SendTextMessageAsync(chatId, $"✅ Акаунт успішно прив'язано до {login}!", replyMarkup: replyKeyboardMarkup, cancellationToken: cancellationToken);
                        }
                        else
                        {
                            string parentLogin = login.StartsWith("@") ? login.Substring(1) : login;
                            var parent = db.Parents.FirstOrDefault(p => p.TelegramUsername != null && p.TelegramUsername.ToLower() == parentLogin.ToLower());
                            if (parent != null)
                            {
                                parent.TelegramChatId = chatId.ToString();
                                db.SaveChanges();
                                await botClient.SendTextMessageAsync(chatId, $"✅ Акаунт батьків прив'язано до {parent.LastName} {parent.FirstName}!", replyMarkup: replyKeyboardMarkup, cancellationToken: cancellationToken);
                            }
                        }
                    }
                }
                else
                {
                    await botClient.SendTextMessageAsync(chatId, 
                        $"👋 Вітаємо у KRSchool Bot, {firstName}!\n\nЯ допоможу вам отримувати оцінки та розклад прямо тут.\nСкористайтеся меню нижче для навігації.", 
                        replyMarkup: replyKeyboardMarkup, 
                        cancellationToken: cancellationToken);
                }
            }
            else if (messageText == "📊 Мої оцінки")
            {
                await botClient.SendTextMessageAsync(chatId, "Ця функція в розробці. Скоро ви зможете бачити тут успішність!", cancellationToken: cancellationToken);
            }
            else if (messageText == "📅 Розклад")
            {
                await botClient.SendTextMessageAsync(chatId, "Розклад на сьогодні уточнюється...", cancellationToken: cancellationToken);
            }
            else if (messageText == "📞 Контакти школи")
            {
                await botClient.SendTextMessageAsync(chatId, "📍 Адреса: вул. Шкільна, 1\n📞 Тел: +380 44 123 4567\n📧 Email: info@krschool.ua", cancellationToken: cancellationToken);
            }
            else if (messageText == "ℹ️ Допомога")
            {
                await botClient.SendTextMessageAsync(chatId, "Якщо ваш акаунт не прив'язано, зверніться до адміністратора в школі.", cancellationToken: cancellationToken);
            }
        }

        private static Task HandlePollingErrorAsync(ITelegramBotClient botClient, Exception exception, CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
}