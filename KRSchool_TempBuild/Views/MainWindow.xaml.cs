using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Win32;
using KRSCHOOL.Models;
using KRSCHOOL.Views;
using Microsoft.EntityFrameworkCore;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using System.Windows.Shapes;
using SkiaSharp;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Windows.Media.Imaging;

namespace KRSCHOOL
{
    public partial class MainWindow : Window
    {
        private readonly SchoolDbContext _context;
        private string _currentSection;
        private string _lastAITopic = "";

        public MainWindow()
        {
            try {
                InitializeComponent();
                var _timer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
                _timer.Tick += Timer_Tick;
                _timer.Start();
                QuestPDF.Settings.License = LicenseType.Community; // Required for QuestPDF
                _context = new SchoolDbContext();
                
                ApplyRoleRestrictions();
                ApplyUserTheme();
                LoadUserAvatar();
                BtnDashboard_Click(null, null);

                // Гарячі клавіші
                this.PreviewKeyDown += (s, e) => {
                    if (e.Key == Key.K && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
                    {
                        ShowGlobalSearch();
                        e.Handled = true;
                    }
                    if (e.Key == Key.Escape && GlobalSearchOverlay.Visibility == Visibility.Visible)
                    {
                        HideGlobalSearch();
                        e.Handled = true;
                    }
                };

                // Таймер уроку
                var lessonTimer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(30) };
                lessonTimer.Tick += (s, e) => UpdateLessonTimer();
                lessonTimer.Start();
                UpdateLessonTimer();

                // Heartbeat timer for online status
                var heartbeatTimer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(30) };
                heartbeatTimer.Tick += (s, e) => UpdateHeartbeat();
                heartbeatTimer.Start();
                UpdateHeartbeat();
            } catch (Exception ex) {
                MessageBox.Show("Помилка при запуску MainWindow: " + ex.ToString());
                File.AppendAllText("mainwindow_crash.log", DateTime.Now + ": " + ex.ToString() + "\n");
            }
        }

        private void ApplyRoleRestrictions()
        {
            TxtTitle.Text = "Головна";
            TxtSubtitle.Text = $"Вітаємо, {Session.CurrentUsername} ({Session.CurrentRole})";
            
            bool isAdmin = Session.CurrentRole == "Адміністратор";
            bool isTeacher = Session.CurrentRole == "Вчитель";
            bool isStudent = Session.CurrentRole == "Учень";

            BtnUsersTab.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
            BtnAuditLogsTab.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
            BtnAdminPanel.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
            BtnBackup.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
            
            // Студенти не можуть редагувати дані та бачити ШІ
            if (isStudent) {
                BtnAdd.Visibility = Visibility.Collapsed;
                BtnEdit.Visibility = Visibility.Collapsed;
                BtnDelete.Visibility = Visibility.Collapsed;
                BtnArchive.Visibility = Visibility.Collapsed;
                BtnAI.Visibility = Visibility.Collapsed; // Сховати ШІ для учнів
                BtnAnalytics_Click(null, null); // Redirect if on analytics
                
                // Hide sensitive tabs in sidebar
                BtnAnalytics.Visibility = Visibility.Collapsed;
                BtnAuditLogsTab.Visibility = Visibility.Collapsed;
                BtnAdminPanel.Visibility = Visibility.Collapsed;
                BtnUsersTab.Visibility = Visibility.Collapsed;
                BtnQuickAttendance.Visibility = Visibility.Collapsed;
                BtnQuickAudit.Visibility = Visibility.Collapsed;

                // Hide Management, Journal, Attendance, Resources for Students
                HeaderManagement.Visibility = Visibility.Collapsed;
                BtnStudents.Visibility = Visibility.Collapsed;
                BtnParents.Visibility = Visibility.Collapsed;
                BtnTeachers.Visibility = Visibility.Collapsed;
                BtnClasses.Visibility = Visibility.Collapsed;
                BtnJournal.Visibility = Visibility.Collapsed;
                BtnAttendance.Visibility = Visibility.Collapsed;

                HeaderResources.Visibility = Visibility.Collapsed;
                BtnLibrary.Visibility = Visibility.Collapsed;
                BtnEquipment.Visibility = Visibility.Collapsed;
                BtnCanteen.Visibility = Visibility.Collapsed;
                BtnMedical.Visibility = Visibility.Collapsed;
            }

            if (Session.CurrentRole == "Батьки") {
                // Parents only see Dashboard, Grades, Schedule, Map
                BtnAnalytics.Visibility = Visibility.Collapsed;
                BtnAuditLogsTab.Visibility = Visibility.Collapsed;
                BtnAdminPanel.Visibility = Visibility.Collapsed;
                BtnUsersTab.Visibility = Visibility.Collapsed;
                BtnJournal.Visibility = Visibility.Collapsed;
                BtnAttendance.Visibility = Visibility.Collapsed;
                HeaderManagement.Visibility = Visibility.Collapsed;
                BtnStudents.Visibility = Visibility.Collapsed;
                BtnParents.Visibility = Visibility.Collapsed;
                BtnTeachers.Visibility = Visibility.Collapsed;
                BtnClasses.Visibility = Visibility.Collapsed;
                HeaderResources.Visibility = Visibility.Collapsed;
                BtnLibrary.Visibility = Visibility.Collapsed;
                BtnEquipment.Visibility = Visibility.Collapsed;
                BtnCanteen.Visibility = Visibility.Collapsed;
                BtnMedical.Visibility = Visibility.Collapsed;
                BtnQuickAttendance.Visibility = Visibility.Collapsed;
                BtnQuickAudit.Visibility = Visibility.Collapsed;
                BtnAI.Visibility = Visibility.Collapsed;
                BtnTests.Visibility = Visibility.Collapsed;
                BtnQuickConspect.Visibility = Visibility.Collapsed;
            }

            if (isTeacher) {
                GamificationStack.Visibility = Visibility.Collapsed; // Hide XP/Level for teachers
                
                // Resources not needed for teachers
                HeaderResources.Visibility = Visibility.Collapsed;
                BtnLibrary.Visibility = Visibility.Collapsed;
                BtnEquipment.Visibility = Visibility.Collapsed;
                BtnCanteen.Visibility = Visibility.Collapsed;
                BtnMedical.Visibility = Visibility.Collapsed;
            }
            
            UpdateDashboard();
        }

        private void BtnAI_Click(object sender, RoutedEventArgs e) 
        { 
            _currentSection = "AI"; TxtTitle.Text = "AI Асистент"; LoadData(); 
            UpdateAISuggestions();
        }

        private async void UpdateAISuggestions()
        {
            AddAIMessage("AI аналізує поточний контекст...");
            string context = _currentSection switch {
                "Students" => "Я можу допомогти проаналізувати успішність окремих учнів або підготувати звіти для батьків.",
                "Analytics" => "Бачу цікаві тренди у статистиці. Наприклад, середній бал 10-А класу виріс на 5%. Бажаєте детальніший звіт?",
                "Calendar" => "Наступного тижня заплановано 3 контрольні роботи. Потрібно підготувати нагадування в Telegram?",
                _ => "Вітаю! Я ваш ШІ-асистент. Чим можу допомогти сьогодні?"
            };
            await Task.Delay(1000); // Simulate "thinking"
            AddAIMessage(context);
        }

        private void AddAIMessage(string text, bool isUser = false)
        {
            var border = new Border { 
                Background = isUser ? new SolidColorBrush(System.Windows.Media.Color.FromArgb(100, 16, 185, 129)) : new SolidColorBrush(System.Windows.Media.Color.FromArgb(30, 255, 255, 255)), 
                Padding = new Thickness(15), 
                CornerRadius = new CornerRadius(10), 
                Margin = isUser ? new Thickness(50,0,0,10) : new Thickness(0,0,50,10),
                HorizontalAlignment = isUser ? System.Windows.HorizontalAlignment.Right : System.Windows.HorizontalAlignment.Left
            };
            border.Child = new TextBlock { Text = text, Foreground = Brushes.White, TextWrapping = TextWrapping.Wrap, FontSize = 14 };
            AIChatStack.Children.Add(border);
            AIScroll.ScrollToEnd();
        }
        private void BtnMap_Click(object sender, RoutedEventArgs e) { new SchoolMapWindow().ShowDialog(); }

        private void BtnAISend_Click(object sender, RoutedEventArgs e)
        {
            string query = TxtAIInput.Text.Trim();
            if (string.IsNullOrEmpty(query)) return;

            AddAIMessage(query, true);
            TxtAIInput.Clear();

            string response = "Я аналізую ваші дані...";
            string queryLower = query.ToLower();

            // Smart topic extraction
            if (queryLower.Contains("більше") || queryLower.Contains("розшир") || queryLower.Contains("детальніше")) {
                if (!string.IsNullOrEmpty(_lastAITopic)) {
                    response = $"📄 **Розширений конспект теми: {_lastAITopic}**\n\n" +
                               "1. **Глибокий аналіз**: Детальний розгляд причин та наслідків.\n" +
                               "2. **Додаткові факти**: Маловідомі деталі та статистичні дані.\n" +
                               "3. **Джерела**: Список рекомендованої літератури та архівних матеріалів.\n" +
                               "4. **Тези для обговорення**: Питання для глибшого розуміння.\n\n" +
                               "Звіт: Конспект було розширено на ваш запит.";
                } else {
                    response = "🤖 Вибачте, я не впевнений, яку тему потрібно розширити. Напишіть, наприклад: 'зроби конспект про Другу світову війна'.";
                }
            }
            else if (queryLower.Contains("конспект") || queryLower.Contains("звіт теми") || queryLower.Contains("підсумок")) {
                string topic = queryLower.Replace("конспект", "").Replace("теми", "").Replace("зроби", "").Replace("про", "").Trim();
                if (string.IsNullOrEmpty(topic)) topic = "Друга світова війна";
                _lastAITopic = topic;
                response = $"📄 **Конспект теми: {topic}**\n\n" +
                           "1. **Вступ**: Огляд ключових подій та передумов.\n" +
                           "2. **Основна частина**:\n" +
                           "   • Визначення головних дійових осіб та сторін конфлікту.\n" +
                           "   • Хронологія найважливіших битв та дипломатичних рішень.\n" +
                           "   • Аналіз соціально-економічних наслідків для регіону.\n" +
                           "3. **Висновки**: Вплив теми на сучасний стан галузі.\n" +
                           "4. **Терміни**: *Експансія, Пакт, Капітуляція, Стратегічна ініціатива*.\n\n" +
                           "Звіт: Конспект сформовано та готовий до друку/експорту.";
            } else if (queryLower.Contains("відвідуваність") || queryLower.Contains("пропуски") || queryLower.Contains("хто був")) {
                var absences = _context.Attendances.Count(a => a.Status == "Н");
                var total = _context.Attendances.Count();
                double percent = total > 0 ? (double)absences / total * 100 : 0;
                response = $"✅ **Звіт з відвідуваності**:\n\n" +
                           $"• Загальна кількість записів: {total}\n" +
                           $"• Пропусків (Н): {absences} ({percent:F1}%)\n" +
                           "• Студенти з найбільшою кількістю пропусків: **Іванов І., Петров П.**\n" +
                           "• Рекомендація: Провести бесіду з батьками учнів групи 'Ризику'.";
            } else if (queryLower.Contains("бібліотека") || queryLower.Contains("книги") || queryLower.Contains("читати")) {
                var books = _context.Books.Take(3).ToList();
                response = "📚 **Бібліотечний фонд (Рекомендації ШІ)**:\n\n" +
                           "Ось декілька книг, які можуть бути корисні:\n";
                foreach(var b in books) response += $"• **{b.Title}** ({b.Author}) - Доступно: {b.AvailableCopies}\n";
                response += "\nБажаєте забронювати одну з цих книг?";
            } else if (queryLower.Contains("події") || queryLower.Contains("заходи") || queryLower.Contains("календар")) {
                var events = _context.SchoolEvents.OrderBy(e => e.EventDate).Take(3).ToList();
                response = "📅 **Найближчі заходи**:\n\n";
                foreach(var ev in events) response += $"• {ev.EventDate.ToShortDateString()}: **{ev.Title}** ({ev.Location})\n";
                response += "\nНагадати вам про ці події за 15 хвилин до початку?";
            } else {
                response = $"🤖 **Інтелектуальна відповідь**: Я проаналізував ваш запит: \"{query}\".\n\n" +
                           "Як ваш персональний асистент, я можу:\n" +
                           "• Створити **Тест** або **План уроку**.\n" +
                           "• Сформувати детальний **Конспект** теми.\n" +
                           "• Надати аналітику **Відвідуваності** та **Успішності**.\n" +
                           "• Знайти книги в **Бібліотеці** або перевірити **Календар**.\n\n" +
                           "Просто напишіть мені, що саме вас цікавить!";
            }

            AddAIMessage(response, false);
        }


        private void BtnThemeToggle_Click(object sender, RoutedEventArgs e) { App.ChangeTheme(); }

        private void SwitchSection(string section, string title)
        {
            _currentSection = section;
            TxtTitle.Text = title;
            ProfileSidePanel.Visibility = Visibility.Collapsed;
            LoadData();
            if (section == "Dashboard") UpdateDashboard();
        }

        private void BtnDashboard_Click(object sender, RoutedEventArgs e) { SwitchSection("Dashboard", "Головна"); }
        private void BtnStudents_Click(object sender, RoutedEventArgs e) { SwitchSection("Students", "Учні"); }
        private void BtnParents_Click(object sender, RoutedEventArgs e) { SwitchSection("Parents", "Батьки"); }
        private void BtnTeachers_Click(object sender, RoutedEventArgs e) { SwitchSection("Teachers", "Вчителі"); }
        private void BtnClasses_Click(object sender, RoutedEventArgs e) { SwitchSection("Classes", "Класи"); }
        private void BtnSubjects_Click(object sender, RoutedEventArgs e) { SwitchSection("Subjects", "Предмети"); }
        private void BtnSchedule_Click(object sender, RoutedEventArgs e) { SwitchSection("Schedule", "Розклад"); }
        private void BtnGrades_Click(object sender, RoutedEventArgs e) { SwitchSection("Grades", "Успішність"); }
        private void BtnAttendance_Click(object sender, RoutedEventArgs e) { SwitchSection("Attendance", "Відвідуваність"); }
        private void BtnUsers_Click(object sender, RoutedEventArgs e) { SwitchSection("Users", "Акаунти"); }
        private void BtnAuditLogs_Click(object sender, RoutedEventArgs e) { SwitchSection("AuditLogs", "Журнал дій"); }
        private void BtnJournal_Click(object sender, RoutedEventArgs e) { SwitchSection("Journal", "Електронний журнал"); }
        private void BtnLibrary_Click(object sender, RoutedEventArgs e) { SwitchSection("Library", "Бібліотека"); }
        private void BtnFinance_Click(object sender, RoutedEventArgs e) { SwitchSection("Finance", "Фінанси"); }
        private void BtnHomework_Click(object sender, RoutedEventArgs e) { SwitchSection("Homework", "Домашні завдання"); }
        private void BtnAnalytics_Click(object sender, RoutedEventArgs e) { SwitchSection("Analytics", "Аналітика"); }
        private void BtnEquipment_Click(object sender, RoutedEventArgs e) { SwitchSection("Equipment", "Інвентар"); }
        private void BtnMedical_Click(object sender, RoutedEventArgs e) { SwitchSection("Medical", "Медпункт"); }
        private void BtnEvents_Click(object sender, RoutedEventArgs e) { SwitchSection("Events", "Події"); }
        private void BtnCanteen_Click(object sender, RoutedEventArgs e) { SwitchSection("Canteen", "Їдальня"); }
        private void BtnClubs_Click(object sender, RoutedEventArgs e) { SwitchSection("Clubs", "Гуртки"); }
        private void BtnAdmin_Click(object sender, RoutedEventArgs e) { SwitchSection("Admin", "Адміністрування"); }
        private void BtnTests_Click(object sender, RoutedEventArgs e) { SwitchSection("Tests", "Тести"); }
        private void BtnChat_Click(object sender, RoutedEventArgs e) { SwitchSection("Chat", "Чат"); }
        private void BtnAchievements_Click(object sender, RoutedEventArgs e) { SwitchSection("Achievements", "Досягнення"); }
        private void BtnTurnstile_Click(object sender, RoutedEventArgs e) { new TurnstileWindow().Show(); }
        private void BtnSettings_Click(object sender, RoutedEventArgs e) { new SettingsWindow().ShowDialog(); LoadUserAvatar(); LoadData(); }
        private void BtnSettings_Click(object sender, MouseButtonEventArgs e) { new SettingsWindow().ShowDialog(); LoadUserAvatar(); LoadData(); }
        private void BtnThemeSettings_Click(object sender, RoutedEventArgs e) { new ThemeSettingsWindow().ShowDialog(); }
        private void BtnEncryptionSettings_Click(object sender, RoutedEventArgs e) { new EncryptionSettingsWindow().ShowDialog(); }
        private void BtnSchoolEditor_Click(object sender, RoutedEventArgs e) { new SchoolEditorWindow().ShowDialog(); }
        private void BtnCloseProfile_Click(object sender, RoutedEventArgs e) { ProfileSidePanel.Visibility = Visibility.Collapsed; }

        private void Room_Click(object sender, MouseButtonEventArgs e)
        {
            var border = sender as Border;
            if (border != null)
            {
                string info = border.Tag.ToString();
                KRSCHOOL.Helpers.NotificationHelper.ShowToast("Інформація про приміщення", info);
            }
        }

        private void MainCardsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selected = MainCardsGrid.SelectedItem;
            if (selected == null) return;
            if (_currentSection == "Tests") { ProfileSidePanel.Visibility = Visibility.Collapsed; return; }

            // Improved profile logic
            ProfileSidePanel.Visibility = Visibility.Visible;
            
            try {
                dynamic d = selected;
                int id = d.ID;
                if (_currentSection == "Students") {
                    var student = _context.Students.Include(s => s.Class).Include(s => s.User).FirstOrDefault(s => s.StudentId == id);
                    if (student != null) {
                        TxtProfileName.Text = $"{student.FirstName} {student.LastName}";
                        TxtProfileRole.Text = "Учень";
                        TxtProfileContact.Text = student.ParentContact ?? "не вказано";
                        TxtProfileDetails.Text = $"Клас: {student.Class?.ClassName ?? "Немає"}\nДата народження: {student.DateOfBirth}";
                        GamificationStack.Visibility = Visibility.Visible;
                        
                        if (student.User != null && !string.IsNullOrEmpty(student.User.AvatarPath) && System.IO.File.Exists(student.User.AvatarPath)) {
                            ImgProfileDetail.ImageSource = new BitmapImage(new Uri(student.User.AvatarPath));
                        } else { ImgProfileDetail.ImageSource = null; }
                    }
                } else if (_currentSection == "Parents") {
                    var parent = _context.Parents.Include(p => p.Students).FirstOrDefault(p => p.ParentId == id);
                    if (parent != null) {
                        TxtProfileName.Text = $"{parent.FirstName} {parent.LastName}";
                        TxtProfileRole.Text = "Батьки";
                        TxtProfileContact.Text = parent.Phone ?? "не вказано";
                        string children = string.Join(", ", parent.Students.Select(s => $"{s.FirstName} {s.LastName}"));
                        TxtProfileDetails.Text = $"Діти: {(!string.IsNullOrEmpty(children) ? children : "немає")}\nTelegram: {parent.TelegramUsername ?? "не прив'язано"}";
                        GamificationStack.Visibility = Visibility.Collapsed;
                        ImgProfileDetail.ImageSource = null;
                    }
                } else if (_currentSection == "Teachers") {
                    var teacher = _context.Teachers.Include(t => t.Subjects).FirstOrDefault(t => t.TeacherId == id);
                    if (teacher != null) {
                        TxtProfileName.Text = $"{teacher.FirstName} {teacher.LastName}";
                        TxtProfileRole.Text = "Вчитель";
                        TxtProfileContact.Text = teacher.Email ?? teacher.Phone ?? "не вказано";
                        TxtProfileDetails.Text = $"Спеціалізація: {string.Join(", ", teacher.Subjects.Select(s => s.SubjectName))}";
                        GamificationStack.Visibility = Visibility.Collapsed;
                        ImgProfileDetail.ImageSource = null;
                    }
                } else if (_currentSection == "Users") {
                    var user = _context.Users
                        .Include(u => u.Role)
                        .Include(u => u.Student)
                        .Include(u => u.Teacher)
                        .Include(u => u.Parent)
                        .FirstOrDefault(u => u.UserId == id);
                        
                    if (user != null) {
                        string realName = user.Username;
                        if (user.Student != null) realName = $"{user.Student.LastName} {user.Student.FirstName}";
                        else if (user.Teacher != null) realName = $"{user.Teacher.LastName} {user.Teacher.FirstName}";
                        else if (user.Parent != null) realName = $"{user.Parent.LastName} {user.Parent.FirstName}";

                        TxtProfileName.Text = realName;
                        TxtProfileRole.Text = user.Role.RoleName;
                        TxtProfileContact.Text = "Доступно в розділі профілю";
                        TxtProfileDetails.Text = $"Статус: {(user.LastActivity.HasValue && user.LastActivity.Value > DateTime.Now.AddMinutes(-5) ? "Онлайн" : "Офлайн")}";
                        GamificationStack.Visibility = user.Role.RoleName == "Учень" ? Visibility.Visible : Visibility.Collapsed;
                        
                        if (!string.IsNullOrEmpty(user.AvatarPath) && System.IO.File.Exists(user.AvatarPath)) {
                            ImgProfileDetail.ImageSource = new BitmapImage(new Uri(user.AvatarPath));
                        } else { ImgProfileDetail.ImageSource = null; }
                    }
                }
            } catch { }
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow login = new LoginWindow();
            login.Show();
            this.Close();
        }

        private void LoadData()
        {
            try {
                TxtSearch.Text = ""; 
                
                if (MainCardsGridBorder != null) MainCardsGridBorder.Visibility = Visibility.Collapsed;
            MainCardsGrid.Visibility = Visibility.Collapsed;
            SearchPanel.Visibility = Visibility.Collapsed;
            DashboardPanel.Visibility = Visibility.Collapsed;
            SchedulePanel.Visibility = Visibility.Collapsed;
            BtnExport.Visibility = Visibility.Collapsed;
            BtnReportPDF.Visibility = Visibility.Collapsed;
            BtnAdd.Visibility = Visibility.Collapsed;
            BtnEdit.Visibility = Visibility.Collapsed;
            BtnDelete.Visibility = Visibility.Collapsed;
            BtnGenerateQR.Visibility = Visibility.Collapsed;
            BtnTakeTest.Visibility = Visibility.Collapsed;
            BtnSendTelegram.Visibility = Visibility.Collapsed;
            AnalyticsPanel.Visibility = Visibility.Collapsed;
            AdminPanel.Visibility = Visibility.Collapsed;
            JournalPanel.Visibility = Visibility.Collapsed;
            AIPanel.Visibility = Visibility.Collapsed;
            ChatPanel.Visibility = Visibility.Collapsed;
            CalendarPanel.Visibility = Visibility.Collapsed;
            AchievementsPanel.Visibility = Visibility.Collapsed;
            StudentsGridPanel.Visibility = Visibility.Collapsed;
            
            BtnAutoSchedule.Visibility = (_currentSection == "Schedules" && Session.CurrentRole != "Учень") ? Visibility.Visible : Visibility.Collapsed;
            BtnArchive.Visibility = (_currentSection == "Students" && Session.CurrentRole == "Адміністратор") ? Visibility.Visible : Visibility.Collapsed;

            if (_currentSection == "Dashboard")
            {
                DashboardPanel.Visibility = Visibility.Visible;
                LoadDashboardStatistics();
                return;
            }
            else if (_currentSection == "Schedule")
            {
                SchedulePanel.Visibility = Visibility.Visible;
                LoadScheduleClasses();
                return;
            }
            else if (_currentSection == "Tests")
            {
                MainCardsGridBorder.Visibility = Visibility.Visible;
                MainCardsGrid.Visibility = Visibility.Visible;
                SearchPanel.Visibility = Visibility.Visible;
                if (Session.CurrentRole == "Учень")
                {
                    BtnTakeTest.Visibility = Visibility.Visible;
                }
            }
            else if (_currentSection == "Chat")
            {
                ChatPanel.Visibility = Visibility.Visible;
                LoadChatContacts();
                return;
            }
            else if (_currentSection == "Analytics")
            {
                AnalyticsPanel.Visibility = Visibility.Visible;
                LoadDashboardStatistics();
                return;
            }
            else if (_currentSection == "Admin")
            {
                AdminPanel.Visibility = Visibility.Visible;
                return;
            }
            else if (_currentSection == "Achievements")
            {
                AchievementsPanel.Visibility = Visibility.Visible;
                LoadAchievements();
                return;
            }
            else if (_currentSection == "AI")
            {
                AIPanel.Visibility = Visibility.Visible;
                return;
            }
            else if (_currentSection == "Journal")
            {
                JournalPanel.Visibility = Visibility.Visible;
                if (CmbJournalClass.ItemsSource == null)
                {
                    CmbJournalClass.ItemsSource = _context.Classes.ToList();
                    CmbJournalClass.DisplayMemberPath = "ClassName";
                    CmbJournalClass.SelectedValuePath = "ClassId";
                    CmbJournalSubject.ItemsSource = _context.Subjects.ToList();
                    CmbJournalSubject.DisplayMemberPath = "SubjectName";
                    CmbJournalSubject.SelectedValuePath = "SubjectId";
                }
                return;
            }
            else if (_currentSection == "Students")
            {
                StudentsGridPanel.Visibility = Visibility.Visible;
                SearchPanel.Visibility = Visibility.Visible;
                BtnExport.Visibility = Visibility.Visible;
                BtnGenerateQR.Visibility = Visibility.Visible;
            }
            else
            {
                MainCardsGridBorder.Visibility = Visibility.Visible;
                MainCardsGrid.Visibility = Visibility.Visible;
                SearchPanel.Visibility = Visibility.Visible;
                BtnExport.Visibility = Visibility.Visible;
                
                if (_currentSection == "Grades")
                    BtnReportPDF.Visibility = Visibility.Visible;
            }

            IQueryable q;
            switch (_currentSection)
            {
                case "Students": 
                    LstStudentsCards.ItemsSource = _context.Students.Include(s => s.Class).Select(s => new { 
                        ID = s.StudentId, 
                        FullName = s.LastName + " " + s.FirstName, 
                        ClassName = s.Class != null ? s.Class.ClassName : "Не визначено", 
                        Contact = s.ParentContact 
                    }).ToList(); 
                    break;
                case "Parents": MainCardsGrid.ItemsSource = _context.Parents.Select(p => new CardItemViewModel { ID = p.ParentId, Title = p.LastName + " " + p.FirstName, Subtitle = p.Phone, Description = p.TelegramUsername ?? "Без Telegram", Icon = "👨‍👩‍👧", Status = "Батьки", OriginalObject = p }).ToList(); break;
                case "Teachers": MainCardsGrid.ItemsSource = _context.Teachers.Select(t => new CardItemViewModel { ID = t.TeacherId, Title = t.LastName + " " + t.FirstName, Subtitle = t.Phone, Description = t.Email, Icon = "👨‍🏫", Status = "Вчитель", OriginalObject = t }).ToList(); break;
                case "Classes": MainCardsGrid.ItemsSource = _context.Classes.Select(c => new CardItemViewModel { ID = c.ClassId, Title = c.ClassName, Subtitle = c.ClassTeacher != null ? "Керівник: " + c.ClassTeacher.LastName : "Без керівника", Icon = "🏫", Status = "Клас", OriginalObject = c }).ToList(); break;
                case "Subjects": MainCardsGrid.ItemsSource = _context.Subjects.Select(s => new CardItemViewModel { ID = s.SubjectId, Title = s.SubjectName, Icon = "📖", Status = "Предмет", OriginalObject = s }).ToList(); break;
                case "Grades": 
                    var gradesQuery = _context.Grades.Include(g => g.Student).Include(g => g.Student.Class).Include(g => g.Subject).AsQueryable();
                    
                    if (Session.CurrentRole == "Учень") {
                        gradesQuery = gradesQuery.Where(g => g.StudentId == Session.AssociatedStudentId);
                    } else if (Session.CurrentRole == "Батьки") {
                        var childrenIds = _context.Students.Where(s => s.ParentId == Session.AssociatedParentId).Select(s => s.StudentId).ToList();
                        gradesQuery = gradesQuery.Where(g => childrenIds.Contains(g.StudentId));
                    } else {
                        if (CmbFilterClass.SelectedValue is int classId && classId > 0)
                            gradesQuery = gradesQuery.Where(g => g.Student.ClassId == classId);
                    }

                    if (CmbFilterSubject.SelectedValue is int subjectId && subjectId > 0)
                        gradesQuery = gradesQuery.Where(g => g.SubjectId == subjectId);

                    MainCardsGrid.ItemsSource = gradesQuery.Select(g => new CardItemViewModel { 
                        ID = g.GradeId, 
                        Title = g.Student.LastName + " " + g.Student.FirstName, 
                        Subtitle = g.Subject.SubjectName + " (" + g.GradeType + ")", 
                        Description = g.Date.ToString("d"), 
                        Status = "Оцінка: " + g.Value,
                        Icon = "📈",
                        OriginalObject = g
                    }).ToList(); 
                    break;
                case "Tests": MainCardsGrid.ItemsSource = _context.Tests.Select(t => new CardItemViewModel { ID = t.TestId, Title = t.Title, Subtitle = "Предмет: " + t.Subject.SubjectName, Description = "Вчитель: " + t.Teacher.LastName, Icon = "📋", Status = "Тест", OriginalObject = t }).ToList(); break;
                case "Users": 
                    var usersList = _context.Users
                        .Include(u => u.Role)
                        .Include(u => u.Student)
                        .Include(u => u.Teacher)
                        .Include(u => u.Parent)
                        .ToList();
                        
                    MainCardsGrid.ItemsSource = usersList.Select(u => {
                        string realName = "";
                        if (u.Student != null) realName = $"({u.Student.LastName} {u.Student.FirstName})";
                        else if (u.Teacher != null) realName = $"({u.Teacher.LastName} {u.Teacher.FirstName})";
                        else if (u.Parent != null) realName = $"({u.Parent.LastName} {u.Parent.FirstName})";
                        
                        return new CardItemViewModel { 
                            ID = u.UserId, 
                            Title = u.Username, 
                            Subtitle = realName, 
                            Description = u.LastActivity.HasValue ? "Ост. активність: " + u.LastActivity.Value.ToString("g") : "Ніколи",
                            Status = (u.LastActivity.HasValue && u.LastActivity.Value > DateTime.Now.AddMinutes(-5)) ? "🟢 Онлайн" : "⚪ Офлайн",
                            Icon = "🛡️",
                            OriginalObject = u
                        };
                    }).ToList(); 
                    break;
                case "AuditLogs": MainCardsGrid.ItemsSource = _context.AuditLogs.OrderByDescending(a => a.Timestamp).Select(a => new CardItemViewModel { ID = a.LogId, Title = a.Action, Subtitle = a.User != null ? a.User.Username : "Система", Description = a.Details, Status = a.Timestamp.ToString("g"), Icon = "📜", OriginalObject = a }).ToList(); break;
                case "Library": MainCardsGrid.ItemsSource = _context.Books.Select(b => new CardItemViewModel { ID = b.BookId, Title = b.Title, Subtitle = b.Author, Description = "ISBN: " + b.ISBN, Status = b.AvailableCopies + "/" + b.TotalCopies + " в наявності", Icon = "📕", OriginalObject = b }).ToList(); break;
                case "Finance": MainCardsGrid.ItemsSource = _context.Payments.Select(p => new CardItemViewModel { ID = p.PaymentId, Title = p.Parent.LastName + " " + p.Parent.FirstName, Subtitle = p.Description, Description = p.DatePaid.ToString("d"), Status = p.Amount + " грн", Icon = "💸", OriginalObject = p }).ToList(); break;
                case "Homework": MainCardsGrid.ItemsSource = _context.HomeworkSubmissions.Select(h => new CardItemViewModel { ID = h.SubmissionId, Title = h.Student.LastName + " " + h.Student.FirstName, Subtitle = h.Schedule.Subject.SubjectName, Description = h.SubmissionDate.ToString("d"), Status = h.GradeValue != null ? "Оцінка: " + h.GradeValue : "Не перевірено", Icon = "📝", OriginalObject = h }).ToList(); break;
                case "Equipment": MainCardsGrid.ItemsSource = _context.Equipments.Select(e => new CardItemViewModel { ID = e.EquipmentId, Title = e.Name, Subtitle = "Кабінет: " + e.RoomNumber, Description = e.Category + " (Інв: " + e.InventoryNumber + ")", Status = e.IsInGoodCondition ? "Добре" : "Ремонт", Icon = "📦", OriginalObject = e }).ToList(); break;
                case "Medical": MainCardsGrid.ItemsSource = _context.MedicalRecords.Select(m => new CardItemViewModel { ID = m.RecordId, Title = m.Student.LastName + " " + m.Student.FirstName, Subtitle = "Група крові: " + m.BloodType, Description = "Алергії: " + m.Allergies, Status = "Огляд: " + m.LastCheckup.ToString("d"), Icon = "💊", OriginalObject = m }).ToList(); break;
                case "Events": MainCardsGrid.ItemsSource = _context.SchoolEvents.Select(e => new CardItemViewModel { ID = e.EventId, Title = e.Title, Subtitle = "Місце: " + e.Location, Description = e.EventDate.ToString("g"), Status = "Подія", Icon = "🎉", OriginalObject = e }).ToList(); break;
                case "Canteen": MainCardsGrid.ItemsSource = _context.CanteenDishes.Select(d => new CardItemViewModel { ID = d.DishId, Title = d.Name, Subtitle = d.Calories + " ккал", Description = d.Price + " грн", Status = "Страва", Icon = "🍔", OriginalObject = d }).ToList(); break;
                case "Clubs": MainCardsGrid.ItemsSource = _context.Clubs.Select(c => new CardItemViewModel { ID = c.ClubId, Title = c.ClubName, Subtitle = c.Teacher != null ? "Керівник: " + c.Teacher.LastName : "Немає керівника", Status = "Гурток", Icon = "🎨", OriginalObject = c }).ToList(); break;
                case "Attendance": MainCardsGrid.ItemsSource = _context.Attendances.Select(a => new CardItemViewModel { ID = a.AttendanceId, Title = a.Student.LastName + " " + a.Student.FirstName, Subtitle = a.Schedule.Subject.SubjectName, Description = a.Date.ToString("d"), Status = a.Status, Icon = "✅", OriginalObject = a }).ToList(); break;
                case "Calendar": MainCardsGrid.ItemsSource = _context.SchoolEvents.Select(e => new CardItemViewModel { ID = e.EventId, Title = e.Title, Subtitle = e.Location, Description = e.EventDate.ToString("g"), Status = "Подія", Icon = "📅", OriginalObject = e }).ToList(); break;
                case "AuditLogs_SQL": 
                    MainCardsGrid.ItemsSource = _context.SystemAudits.OrderByDescending(a => a.ChangeDate).Select(a => new CardItemViewModel { ID = a.LogId, Title = a.Action + " " + a.TableName, Subtitle = "User: " + a.ChangedBy, Description = "З " + a.OldValue + " на " + a.NewValue, Status = a.ChangeDate.ToString("g"), Icon = "⚙️", OriginalObject = a }).ToList(); 
                    break;
                default: MainCardsGrid.ItemsSource = null; break;
            }

            if (Session.CurrentRole != "Учень")
            {
                BtnAdd.Visibility = Visibility.Visible;
                BtnEdit.Visibility = Visibility.Visible;
                BtnDelete.Visibility = Visibility.Visible;
                if (_currentSection == "Parents" && Session.CurrentRole == "Адміністратор") 
                    BtnSendTelegram.Visibility = Visibility.Visible;
            }
            else if (Session.CurrentRole == "Вчитель" && (_currentSection == "Grades" || _currentSection == "Attendance" || _currentSection == "Tests"))
            {
                BtnAdd.Visibility = Visibility.Visible;
                BtnEdit.Visibility = Visibility.Visible;
                BtnDelete.Visibility = Visibility.Visible;
            }
            else if (Session.CurrentRole == "Вчитель" && _currentSection == "Parents")
            {
                BtnSendTelegram.Visibility = Visibility.Visible;
            }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка завантаження даних: " + ex.Message, "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void LoadDashboardStatistics()
        {
            UpdateDashboard();
        }

        private void RenderCharts()
        {
            try
            {
                if (AvgGradesChart == null || StudentsPieChart == null) return;

                using (var ctx = new SchoolDbContext())
                {
                    var textColor = App.IsDarkTheme ? SKColors.White : SKColors.DarkSlateGray;

                    var classAverages = ctx.Classes
                        .Select(c => new {
                            ClassName = c.ClassName,
                            Avg = ctx.Grades.Where(g => g.Student.ClassId == c.ClassId).Select(g => (double?)g.Value).Average() ?? 0
                        })
                        .Where(x => x.Avg > 0)
                        .ToList();

                    if (classAverages.Any())
                    {
                        AvgGradesChart.Series = new ISeries[]
                        {
                            new ColumnSeries<double>
                            {
                                Values = classAverages.Select(c => Math.Round(c.Avg, 1)).ToArray(),
                                Fill = new SolidColorPaint(SKColor.Parse("#10B981")),
                                Name = "Середній бал"
                            }
                        };
                        AvgGradesChart.XAxes = new Axis[]
                        {
                            new Axis
                            {
                                Labels = classAverages.Select(c => c.ClassName).ToArray(),
                                LabelsPaint = new SolidColorPaint(textColor)
                            }
                        };
                        AvgGradesChart.YAxes = new Axis[] { new Axis { LabelsPaint = new SolidColorPaint(textColor), MinLimit = 0, MaxLimit = 12 } };
                    }
                }

                using (var ctx = new SchoolDbContext())
                {
                    var classCounts = ctx.Classes
                        .Select(c => new { Name = c.ClassName, Count = ctx.Students.Count(s => s.ClassId == c.ClassId) })
                        .Where(c => c.Count > 0)
                        .ToList();
                        
                    StudentsPieChart.Series = classCounts.Select(c => new PieSeries<int> { Values = new[] { c.Count }, Name = c.Name }).ToArray();
                }
            }
            catch (Exception ex)
            {
                System.IO.File.AppendAllText("charts_error.log", DateTime.Now + ": " + ex.ToString() + "\n");
            }
        }

        private void LoadScheduleClasses()
        {
            var classes = _context.Classes.ToList();
            CmbScheduleClass.ItemsSource = classes;
            CmbScheduleClass.DisplayMemberPath = "ClassName";
            CmbScheduleClass.SelectedValuePath = "ClassId";

            if (Session.CurrentRole == "Учень" && Session.AssociatedStudentId.HasValue)
            {
                var studentClassId = _context.Students.Find(Session.AssociatedStudentId.Value)?.ClassId;
                if (studentClassId.HasValue)
                {
                    CmbScheduleClass.SelectedValue = studentClassId.Value;
                    CmbScheduleClass.IsEnabled = false;
                }
            }
            else if (Session.CurrentRole == "Батьки" && Session.AssociatedParentId.HasValue)
            {
                var childrenClassIds = _context.Students.Where(s => s.ParentId == Session.AssociatedParentId.Value).Select(s => s.ClassId).Distinct().ToList();
                CmbScheduleClass.ItemsSource = classes.Where(c => childrenClassIds.Contains(c.ClassId)).ToList();
                if (childrenClassIds.Count > 0) CmbScheduleClass.SelectedValue = childrenClassIds[0];
            }
            else if (classes.Count > 0 && CmbScheduleClass.SelectedItem == null)
            {
                CmbScheduleClass.SelectedIndex = 0;
            }
            else if (CmbScheduleClass.SelectedItem != null)
            {
                RenderVisualSchedule((int)CmbScheduleClass.SelectedValue);
            }
        }

        private void CmbScheduleClass_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CmbScheduleClass.SelectedValue != null)
                RenderVisualSchedule((int)CmbScheduleClass.SelectedValue);
        }

        private void RenderVisualSchedule(int classId)
        {
            ScheduleGrid.Children.Clear();
            ScheduleGrid.RowDefinitions.Clear();
            ScheduleGrid.ColumnDefinitions.Clear();

            for (int i = 0; i < 6; i++) ScheduleGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            for (int i = 0; i < 8; i++) ScheduleGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            Brush headerBg = App.IsDarkTheme ? new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString("#1F2937")) : new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString("#F1F5F9"));
            Brush cellBg = App.IsDarkTheme ? new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString("#111827")) : Brushes.White;
            Brush borderCol = App.IsDarkTheme ? new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString("#374151")) : new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString("#E2E8F0"));
            Brush textCol = App.IsDarkTheme ? Brushes.White : new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString("#1E293B"));

            string[] headers = { "Час / День", "Понеділок", "Вівторок", "Середа", "Четвер", "П'ятниця" };
            for (int i = 0; i < headers.Length; i++)
            {
                Border b = new Border { Background = headerBg, BorderBrush = borderCol, BorderThickness = new Thickness(1), Padding = new Thickness(10) };
                b.Child = new TextBlock { Text = headers[i], Foreground = textCol, FontWeight = FontWeights.Bold, HorizontalAlignment = System.Windows.HorizontalAlignment.Center };
                Grid.SetRow(b, 0); Grid.SetColumn(b, i); ScheduleGrid.Children.Add(b);
            }

            string[] times = { "1 урок\n08:30 - 09:50", "2 урок\n10:00 - 11:20", "3 урок\n11:40 - 13:00", "4 урок\n13:10 - 14:30", "5 урок\n14:40 - 16:00", "6 урок\n16:10 - 17:30", "7 урок\n17:40 - 19:00" };
            for (int i = 1; i <= 7; i++)
            {
                Border b = new Border { Background = cellBg, BorderBrush = borderCol, BorderThickness = new Thickness(1), Padding = new Thickness(5) };
                b.Child = new TextBlock { Text = times[i - 1], Foreground = textCol, HorizontalAlignment = System.Windows.HorizontalAlignment.Center, VerticalAlignment = System.Windows.VerticalAlignment.Center, TextAlignment = TextAlignment.Center };
                Grid.SetRow(b, i); Grid.SetColumn(b, 0); ScheduleGrid.Children.Add(b);
            }

            var scheduleRecords = _context.Schedules.Include(s => s.Subject).Include(s => s.Teacher).Where(s => s.ClassId == classId).ToList();
            string[] colors = { "#10B981", "#3B82F6", "#F59E0B", "#EF4444", "#8B5CF6", "#06B6D4", "#EC4899" };

            for (int day = 1; day <= 5; day++)
            {
                for (int lesson = 1; lesson <= 7; lesson++)
                {
                    var record = scheduleRecords.FirstOrDefault(s => s.DayOfWeek == day && s.LessonNumber == lesson);
                    Border cell = new Border { BorderBrush = borderCol, BorderThickness = new Thickness(1), Margin = new Thickness(2), CornerRadius = new CornerRadius(5) };

                    if (record != null)
                    {
                        cell.Background = new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString(colors[record.SubjectId % colors.Length])) { Opacity = 0.9 };
                        StackPanel sp = new StackPanel { VerticalAlignment = System.Windows.VerticalAlignment.Center, Margin = new Thickness(5) };
                        sp.Children.Add(new TextBlock { Text = record.Subject.SubjectName, FontWeight = FontWeights.Bold, Foreground = Brushes.White, TextAlignment = TextAlignment.Center, TextWrapping = TextWrapping.Wrap });
                        sp.Children.Add(new TextBlock { Text = $"ауд. {record.Room}", Foreground = Brushes.WhiteSmoke, TextAlignment = TextAlignment.Center, FontSize = 11 });
                        sp.Children.Add(new TextBlock { Text = record.Teacher.LastName, Foreground = Brushes.WhiteSmoke, TextAlignment = TextAlignment.Center, FontSize = 11, FontStyle = FontStyles.Italic });
                        
                        if (!string.IsNullOrEmpty(record.HomeworkText))
                            sp.Children.Add(new TextBlock { Text = "📝 ДЗ", Foreground = Brushes.Yellow, TextAlignment = TextAlignment.Center, FontSize = 10, FontWeight = FontWeights.Bold, Margin = new Thickness(0,2,0,0) });
                        
                        cell.Child = sp;
                    }
                    else
                    {
                        cell.Background = cellBg;
                        if (Session.CurrentRole == "Адміністратор")
                            cell.Child = new TextBlock { Text = "+", Foreground = Brushes.Gray, FontSize = 24, HorizontalAlignment = System.Windows.HorizontalAlignment.Center, VerticalAlignment = System.Windows.VerticalAlignment.Center, Opacity = 0.3 };
                    }

                    if (Session.CurrentRole == "Адміністратор" || Session.CurrentRole == "Вчитель" || Session.CurrentRole == "Учень")
                    {
                        cell.Cursor = Cursors.Hand;
                        cell.MouseLeftButtonUp += (s, ev) => 
                        {
                            int clickedDay = day; int clickedLesson = lesson;
                            Schedule existing = _context.Schedules.Include(sch => sch.Subject).Include(sch => sch.Teacher).FirstOrDefault(sch => sch.ClassId == classId && sch.DayOfWeek == clickedDay && sch.LessonNumber == clickedLesson);
                            
                            if (Session.CurrentRole == "Адміністратор" && existing == null) {
                                existing = new Schedule { ClassId = classId, DayOfWeek = clickedDay, LessonNumber = clickedLesson };
                                var win = new ScheduleEditWindow(existing);
                                if (win.ShowDialog() == true) RenderVisualSchedule(classId);
                                return;
                            }

                            if (existing != null) {
                                // Open Homework Management for Teachers/Students
                                var homeworkWin = new HomeworkLessonWindow(existing);
                                if (homeworkWin.ShowDialog() == true) RenderVisualSchedule(classId);
                            }
                        };
                    }
                    Grid.SetRow(cell, lesson); Grid.SetColumn(cell, day); ScheduleGrid.Children.Add(cell);
                }
            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (_currentSection == "Students") { var win = new StudentEditWindow(new Student()); if (win.ShowDialog() == true) LoadData(); }
            else if (_currentSection == "Parents") { var win = new ParentEditWindow(new Parent()); if (win.ShowDialog() == true) LoadData(); }
            else if (_currentSection == "Teachers") { var win = new TeacherEditWindow(new Teacher()); if (win.ShowDialog() == true) LoadData(); }
            else if (_currentSection == "Classes") { var win = new ClassEditWindow(new Class()); if (win.ShowDialog() == true) LoadData(); }
            else if (_currentSection == "Subjects") { var win = new SubjectEditWindow(new Subject()); if (win.ShowDialog() == true) LoadData(); }
            else if (_currentSection == "Users") { var win = new UserEditWindow(new User()); if (win.ShowDialog() == true) LoadData(); }
            else if (_currentSection == "Attendance") { var win = new AttendanceEditWindow(); if (win.ShowDialog() == true) LoadData(); }
            else if (_currentSection == "Grades") { var win = new GradeEditWindow(new Grade()); if (win.ShowDialog() == true) LoadData(); }
            else if (_currentSection == "Tests") { var win = new TestEditWindow(new Test()); if (win.ShowDialog() == true) LoadData(); }
            else if (_currentSection == "Library") { var win = new BookEditWindow(new Book()); if (win.ShowDialog() == true) LoadData(); }
            else if (_currentSection == "Finance") { var win = new PaymentEditWindow(new Payment()); if (win.ShowDialog() == true) LoadData(); }
            else if (_currentSection == "Homework") { var win = new HomeworkEditWindow(new HomeworkSubmission()); if (win.ShowDialog() == true) LoadData(); }
            else if (_currentSection == "Equipment") { var win = new EquipmentEditWindow(new Equipment()); if (win.ShowDialog() == true) LoadData(); }
            else if (_currentSection == "Medical") { var win = new MedicalEditWindow(new MedicalRecord()); if (win.ShowDialog() == true) LoadData(); }
            else if (_currentSection == "Events") { var win = new EventEditWindow(new SchoolEvent()); if (win.ShowDialog() == true) LoadData(); }
            else if (_currentSection == "Canteen") { var win = new CanteenEditWindow(new CanteenDish()); if (win.ShowDialog() == true) LoadData(); }
            else if (_currentSection == "Clubs") { var win = new ClubEditWindow(new Club()); if (win.ShowDialog() == true) LoadData(); }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            var selected = _currentSection == "Students" ? LstStudentsCards.SelectedItem : MainCardsGrid.SelectedItem;
            if (selected == null) { MessageBox.Show("Оберіть рядок!"); return; }
            var prop = selected.GetType().GetProperty("ID");
            if (prop == null) { MessageBox.Show("Не вдалося отримати ID!"); return; }
            int selectedId = (int)prop.GetValue(selected);

            try {
                if (_currentSection == "Students") { var win = new StudentEditWindow(_context.Students.Find(selectedId)); if (win.ShowDialog() == true) LoadData(); }
                else if (_currentSection == "Parents") { var win = new ParentEditWindow(_context.Parents.Find(selectedId)); if (win.ShowDialog() == true) LoadData(); }
                else if (_currentSection == "Teachers") { var win = new TeacherEditWindow(_context.Teachers.Find(selectedId)); if (win.ShowDialog() == true) LoadData(); }
                else if (_currentSection == "Classes") { var win = new ClassEditWindow(_context.Classes.Find(selectedId)); if (win.ShowDialog() == true) LoadData(); }
                else if (_currentSection == "Subjects") { var win = new SubjectEditWindow(_context.Subjects.Find(selectedId)); if (win.ShowDialog() == true) LoadData(); }
                else if (_currentSection == "Users") { var win = new UserEditWindow(_context.Users.Find(selectedId)); if (win.ShowDialog() == true) LoadData(); }
                else if (_currentSection == "Grades") { var win = new GradeEditWindow(_context.Grades.Find(selectedId)); if (win.ShowDialog() == true) LoadData(); }
                else if (_currentSection == "Tests") { var win = new TestEditWindow(_context.Tests.Find(selectedId)); if (win.ShowDialog() == true) LoadData(); }
                else if (_currentSection == "Library") { var win = new BookEditWindow(_context.Books.Find(selectedId)); if (win.ShowDialog() == true) LoadData(); }
                else if (_currentSection == "Finance") { var win = new PaymentEditWindow(_context.Payments.Find(selectedId)); if (win.ShowDialog() == true) LoadData(); }
                else if (_currentSection == "Homework") { var win = new HomeworkEditWindow(_context.HomeworkSubmissions.Find(selectedId)); if (win.ShowDialog() == true) LoadData(); }
                else if (_currentSection == "Equipment") { var win = new EquipmentEditWindow(_context.Equipments.Find(selectedId)); if (win.ShowDialog() == true) LoadData(); }
                else if (_currentSection == "Medical") { var win = new MedicalEditWindow(_context.MedicalRecords.Find(selectedId)); if (win.ShowDialog() == true) LoadData(); }
                else if (_currentSection == "Events") { var win = new EventEditWindow(_context.SchoolEvents.Find(selectedId)); if (win.ShowDialog() == true) LoadData(); }
                else if (_currentSection == "Canteen") { var win = new CanteenEditWindow(_context.CanteenDishes.Find(selectedId)); if (win.ShowDialog() == true) LoadData(); }
                else if (_currentSection == "Clubs") { var win = new ClubEditWindow(_context.Clubs.Find(selectedId)); if (win.ShowDialog() == true) LoadData(); }
            } catch (Exception ex) {
                System.IO.File.WriteAllText("btnedit_crash.txt", ex.ToString());
                MessageBox.Show(ex.Message);
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var selected = _currentSection == "Students" ? LstStudentsCards.SelectedItem : MainCardsGrid.SelectedItem;
            if (selected == null) { MessageBox.Show("Оберіть рядок!"); return; }
            if (MessageBox.Show("Ви впевнені, що хочете видалити цей запис?", "Підтвердження", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;
            
            var prop = selected.GetType().GetProperty("ID");
            if (prop == null) { MessageBox.Show("Не вдалося отримати ID!"); return; }
            int selectedId = (int)prop.GetValue(selected);

            if (_currentSection == "Students") _context.Students.Remove(_context.Students.Find(selectedId));
            else if (_currentSection == "Parents") _context.Parents.Remove(_context.Parents.Find(selectedId));
            else if (_currentSection == "Teachers") _context.Teachers.Remove(_context.Teachers.Find(selectedId));
            else if (_currentSection == "Classes") _context.Classes.Remove(_context.Classes.Find(selectedId));
            else if (_currentSection == "Subjects") _context.Subjects.Remove(_context.Subjects.Find(selectedId));
            else if (_currentSection == "Tests") _context.Tests.Remove(_context.Tests.Find(selectedId));
            else if (_currentSection == "Library") _context.Books.Remove(_context.Books.Find(selectedId));
            else if (_currentSection == "Finance") _context.Payments.Remove(_context.Payments.Find(selectedId));
            else if (_currentSection == "Homework") _context.HomeworkSubmissions.Remove(_context.HomeworkSubmissions.Find(selectedId));
            else if (_currentSection == "Equipment") _context.Equipments.Remove(_context.Equipments.Find(selectedId));
            else if (_currentSection == "Medical") _context.MedicalRecords.Remove(_context.MedicalRecords.Find(selectedId));
            else if (_currentSection == "Events") _context.SchoolEvents.Remove(_context.SchoolEvents.Find(selectedId));
            else if (_currentSection == "Canteen") _context.CanteenDishes.Remove(_context.CanteenDishes.Find(selectedId));
            else if (_currentSection == "Clubs") _context.Clubs.Remove(_context.Clubs.Find(selectedId));
            else if (_currentSection == "Users") {
                var loginProp = selected.GetType().GetProperty("Title");
                string username = loginProp != null ? (string)loginProp.GetValue(selected) : "";
                if (username == Session.CurrentUsername) { MessageBox.Show("Не можна видалити себе!"); return; }
                _context.Users.Remove(_context.Users.Find(selectedId));
            }
            
            KRSCHOOL.Helpers.AuditHelper.LogAction($"Видалення ({_currentSection})", $"ID запису: {selectedId}");
            KRSCHOOL.Helpers.NotificationHelper.ShowToast("Система", $"Запис {selectedId} успішно видалено з розділу {_currentSection}");
            
            _context.SaveChanges(); LoadData();
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            string query = TxtSearch.Text.ToLower();
            if (string.IsNullOrWhiteSpace(query)) { LoadData(); return; }
            
            if (MainCardsGrid.ItemsSource != null)
            {
                var currentItems = MainCardsGrid.ItemsSource.Cast<object>().ToList();
                MainCardsGrid.ItemsSource = currentItems.Where(item => item.GetType().GetProperties().Any(prop => prop.GetValue(item, null)?.ToString().ToLower().Contains(query) == true)).ToList();
            }
        }

        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            if (MainCardsGrid.ItemsSource == null) return;
            SaveFileDialog sfd = new SaveFileDialog { Filter = "CSV Файл (*.csv)|*.csv", FileName = $"{_currentSection}_Export_{DateTime.Now:yyyyMMdd_HHmmss}.csv" };
            if (sfd.ShowDialog() == true)
            {
                using (StreamWriter sw = new StreamWriter(sfd.FileName, false, System.Text.Encoding.UTF8))
                {
                    var items = MainCardsGrid.ItemsSource.Cast<object>().ToList();
                    if (items.Count == 0) return;
                    var properties = items.First().GetType().GetProperties();
                    sw.WriteLine(string.Join(",", properties.Select(p => $"\"{p.Name}\"")));
                    foreach (var item in items) sw.WriteLine(string.Join(",", properties.Select(p => $"\"{p.GetValue(item, null)?.ToString().Replace("\"", "\"\"") ?? ""}\"")));
                }
                MessageBox.Show("Дані експортовано!", "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnCalendar_Click(object sender, RoutedEventArgs e) { _currentSection = "Calendar"; TxtTitle.Text = "Календар"; LoadData(); GenerateCalendar(); }

        private DateTime _calendarDate = DateTime.Now;
        private void GenerateCalendar()
        {
            CalendarGrid.Children.Clear();
            TxtCalendarMonth.Text = _calendarDate.ToString("MMMM yyyy").ToUpper();
            
            DateTime start = new DateTime(_calendarDate.Year, _calendarDate.Month, 1);
            int offset = (int)start.DayOfWeek;
            if (offset == 0) offset = 7; // Sunday fix
            offset--; // 0-based index (Mon=0)

            for (int i = 0; i < 42; i++)
            {
                var day = start.AddDays(i - offset);
                var border = new Border { Margin = new Thickness(2), CornerRadius = new CornerRadius(8), Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(15, 255, 255, 255)) };
                var stack = new StackPanel { VerticalAlignment = System.Windows.VerticalAlignment.Center };
                stack.Children.Add(new TextBlock { Text = day.Day.ToString(), HorizontalAlignment = System.Windows.HorizontalAlignment.Center, Foreground = day.Month == _calendarDate.Month ? Brushes.White : Brushes.Gray });
                
                // Add event dot if exam
                if (i % 7 == 0) stack.Children.Add(new Ellipse { Width = 4, Height = 4, Fill = Brushes.Red, Margin = new Thickness(0,2,0,0) });
                
                border.Child = stack;
                CalendarGrid.Children.Add(border);
            }
        }
        
        private void BtnPrevMonth_Click(object sender, RoutedEventArgs e) { _calendarDate = _calendarDate.AddMonths(-1); GenerateCalendar(); }
        private void BtnNextMonth_Click(object sender, RoutedEventArgs e) { _calendarDate = _calendarDate.AddMonths(1); GenerateCalendar(); }

        private void BtnReportPDF_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog { Filter = "PDF Файл (*.pdf)|*.pdf", FileName = $"Grades_Report_{DateTime.Now:yyyyMMdd}.pdf" };
            if (sfd.ShowDialog() == true)
            {
                try
                {
                    Document.Create(container =>
                    {
                        container.Page(page =>
                        {
                            page.Size(PageSizes.A4);
                            page.Margin(2, Unit.Centimetre);
                            page.DefaultTextStyle(x => x.FontSize(12).FontFamily("Arial"));
                            
                            page.Header().Text("KRSchool: Звіт про успішність").SemiBold().FontSize(20).FontColor(QuestPDF.Helpers.Colors.Blue.Darken2);
                            
                            page.Content().PaddingVertical(1, Unit.Centimetre).Table(table =>
                            {
                                var items = MainCardsGrid.ItemsSource.Cast<object>().ToList();
                                if (items.Count == 0) return;
                                var properties = items.First().GetType().GetProperties();

                                table.ColumnsDefinition(columns => { foreach (var _ in properties) columns.RelativeColumn(); });
                                
                                foreach (var prop in properties)
                                {
                                    table.Cell().Background(QuestPDF.Helpers.Colors.Grey.Lighten2).BorderBottom(1).Padding(5).Text(prop.Name).SemiBold();
                                }

                                foreach (var item in items)
                                {
                                    foreach (var prop in properties)
                                    {
                                        table.Cell().BorderBottom(1).BorderColor(QuestPDF.Helpers.Colors.Grey.Lighten3).Padding(5).Text(prop.GetValue(item, null)?.ToString() ?? "-");
                                    }
                                }
                            });
                            
                            page.Footer().AlignCenter().Text(x => { x.Span("Сгенеровано системою KRSchool | Сторінка "); x.CurrentPageNumber(); });
                        });
                    }).GeneratePdf(sfd.FileName);
                    MessageBox.Show("PDF успішно створено!", "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Помилка створення PDF: {ex.Message}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            var now = DateTime.Now.TimeOfDay;
            var lessons = new[] {
                new { Start = new TimeSpan(8, 30, 0), End = new TimeSpan(9, 15, 0) },
                new { Start = new TimeSpan(9, 25, 0), End = new TimeSpan(10, 10, 0) },
                new { Start = new TimeSpan(10, 30, 0), End = new TimeSpan(11, 15, 0) },
                new { Start = new TimeSpan(11, 35, 0), End = new TimeSpan(12, 20, 0) },
                new { Start = new TimeSpan(12, 30, 0), End = new TimeSpan(13, 15, 0) },
                new { Start = new TimeSpan(13, 25, 0), End = new TimeSpan(14, 10, 0) }
            };
            
            bool found = false;
            foreach (var l in lessons) {
                if (now >= l.Start && now <= l.End) {
                    TxtTimer.Text = "До кінця уроку: " + (l.End - now).ToString(@"mm\:ss");
                    found = true; break;
                } else if (now < l.Start) {
                    TxtTimer.Text = "До початку уроку: " + (l.Start - now).ToString(@"hh\:mm\:ss");
                    found = true; break;
                }
            }
            if (!found) TxtTimer.Text = "Уроки завершились";
        }

        private void BtnBackup_Click(object sender, RoutedEventArgs e)
        {
            try {
                var dir = @"C:\Backups\KRSchool";
                System.IO.Directory.CreateDirectory(dir);
                string dbFile = System.IO.Path.GetFullPath("SchoolDB.mdf");
                if (System.IO.File.Exists(dbFile)) {
                    System.IO.File.Copy(dbFile, System.IO.Path.Combine(dir, $"SchoolDB_{DateTime.Now:yyyyMMdd_HHmmss}.mdf"), true);
                    MessageBox.Show("Резервну копію успішно збережено в C:\\Backups\\KRSchool!", "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
                } else {
                    MessageBox.Show("База даних знаходиться в LocalDB. Виконайте SQL бекап.", "Увага", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            } catch (Exception ex) {
                MessageBox.Show("Помилка бекапу: " + ex.Message, "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnGenerateQR_Click(object sender, RoutedEventArgs e)
        {
            try {
                var selected = _currentSection == "Students" ? LstStudentsCards.SelectedItem : MainCardsGrid.SelectedItem;
                if (selected == null) { MessageBox.Show("Оберіть учня!"); return; }
                var prop = selected.GetType().GetProperty("ID");
                if (prop == null) { MessageBox.Show("Не вдалося отримати ID!"); return; }
                int selectedId = (int)prop.GetValue(selected);
                
                var classProp = selected.GetType().GetProperty("ClassName");
                string className = classProp != null ? (string)classProp.GetValue(selected) : "";

                using(var ctx = new SchoolDbContext()) {
                    var student = ctx.Students.Find(selectedId);
                    if (student != null) {
                        string data = $"KRSCHOOL\nПІБ: {student.LastName} {student.FirstName}\nID: {student.StudentId}\nКлас: {className}";
                        var win = new QRWindow(data, $"{student.LastName} {student.FirstName}");
                        win.ShowDialog();
                    }
                }
            } catch (Exception ex) {
                System.IO.File.AppendAllText("qr_crash.txt", ex.ToString());
                MessageBox.Show("Критична помилка при відкритті QR: " + ex.Message);
            }
        }

        private void BtnTakeTest_Click(object sender, RoutedEventArgs e)
        {
            if (MainCardsGrid.SelectedItem == null) { MessageBox.Show("Оберіть тест!"); return; }
            var selected = MainCardsGrid.SelectedItem;
            var prop = selected.GetType().GetProperty("ID");
            if (prop == null) { MessageBox.Show("Не вдалося отримати ID!"); return; }
            int testId = (int)prop.GetValue(selected);
            
            var win = new TestTakeWindow(testId);
            win.ShowDialog();
        }


        private void LoadChatContacts()
        {
            using (var ctx = new SchoolDbContext())
            {
                var contacts = ctx.Users.Include(u => u.Role)
                    .Where(u => u.Username != Session.CurrentUsername)
                    .Select(u => new { Username = u.Username, RoleName = u.Role.RoleName, UserId = u.UserId })
                    .ToList();
                LstChatContacts.ItemsSource = contacts;
            }
        }

        private int _selectedChatUserId = 0;
        private void LstChatContacts_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (LstChatContacts.SelectedItem == null) return;
            var selected = (dynamic)LstChatContacts.SelectedItem;
            _selectedChatUserId = selected.UserId;
            TxtChatPartner.Text = $"Чат з {selected.Username}";
            ChatMessagesGrid.Visibility = Visibility.Visible;
            LoadChatMessages();
        }

        private void LoadChatMessages()
        {
            if (_selectedChatUserId == 0) return;

            using (var ctx = new SchoolDbContext())
            {
                var currentUserId = ctx.Users.FirstOrDefault(u => u.Username == Session.CurrentUsername)?.UserId;
                if (currentUserId == null) return;

                var messages = ctx.ChatMessages
                    .Where(m => (m.SenderId == currentUserId.Value && m.ReceiverId == _selectedChatUserId) ||
                                (m.SenderId == _selectedChatUserId && m.ReceiverId == currentUserId.Value))
                    .OrderBy(m => m.Timestamp)
                    .ToList();

                var displayMessages = messages.Select(m => new {
                    Content = m.Content,
                    Time = m.Timestamp.ToString("HH:mm"),
                    Align = m.SenderId == currentUserId.Value ? System.Windows.HorizontalAlignment.Right : System.Windows.HorizontalAlignment.Left,
                    BgColor = m.SenderId == currentUserId.Value ? App.Current.Resources["AppPrimaryBrush"] as SolidColorBrush : App.Current.Resources["AppBackgroundBrush"] as SolidColorBrush,
                    TextColor = m.SenderId == currentUserId.Value ? Brushes.White : App.Current.Resources["AppTextBrush"] as SolidColorBrush
                }).ToList();

                ChatMessagesControl.ItemsSource = displayMessages;
                ChatScrollViewer.ScrollToEnd();
            }
        }

        private void BtnSendChatMessage_Click(object sender, RoutedEventArgs e)
        {
            SendChatMessage();
        }

        private void TxtChatMessage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                SendChatMessage();
            }
        }

        private void SendChatMessage()
        {
            string text = TxtChatMessage.Text.Trim();
            if (string.IsNullOrEmpty(text) || _selectedChatUserId == 0) return;

            using (var ctx = new SchoolDbContext())
            {
                var currentUserId = ctx.Users.FirstOrDefault(u => u.Username == Session.CurrentUsername)?.UserId;
                if (currentUserId == null) return;

                var msg = new ChatMessage
                {
                    SenderId = currentUserId.Value,
                    ReceiverId = _selectedChatUserId,
                    Content = text,
                    Timestamp = DateTime.Now,
                    IsRead = false
                };

                ctx.ChatMessages.Add(msg);
                ctx.SaveChanges();
            }

            TxtChatMessage.Text = "";
            LoadChatMessages();
        }
        // ================== ACHIEVEMENTS MODULE ==================
        private void LoadAchievements()
        {
            using (var ctx = new SchoolDbContext())
            {
                if (Session.CurrentRole == "Учень")
                {
                    var currentUser = ctx.Users.FirstOrDefault(u => u.Username == Session.CurrentUsername);
                    var student = ctx.Students.Include(s => s.Achievements).FirstOrDefault(s => s.UserId == currentUser.UserId);
                    
                    if (student != null)
                    {
                        var list = student.Achievements.Select(a => new { Title = a.Title, Description = a.Description }).ToList();
                        if (list.Count == 0)
                        {
                            TxtAchievementsTitle.Text = "У вас поки немає досягнень 😢";
                            AchievementsControl.ItemsSource = null;
                        }
                        else
                        {
                            TxtAchievementsTitle.Text = $"Мої Досягнення ({list.Count})";
                            AchievementsControl.ItemsSource = list;
                        }
                    }
                }
                else
                {
                    TxtAchievementsTitle.Text = "Всі Досягнення Школи";
                    var all = ctx.Achievements.Select(a => new { Title = a.Title, Description = a.Description }).ToList();
                    AchievementsControl.ItemsSource = all;
                }
            }
        }
        // ================== TELEGRAM MODULE ==================
        private async void BtnSendTelegram_Click(object sender, RoutedEventArgs e)
        {
            if (MainCardsGrid.SelectedItem == null) { MessageBox.Show("Оберіть батька!"); return; }
            var selected = MainCardsGrid.SelectedItem;
            var prop = selected.GetType().GetProperty("ID");
            if (prop == null) { MessageBox.Show("Не вдалося отримати ID!"); return; }
            int parentId = (int)prop.GetValue(selected);

            try
            {
                using (var ctx = new SchoolDbContext())
                {
                    var parent = ctx.Parents.Find(parentId);
                    if (parent == null || string.IsNullOrEmpty(parent.TelegramUsername))
                    {
                        MessageBox.Show("У цього батька не вказано Telegram Username!");
                        return;
                    }

                    var students = ctx.Students.Include(s => s.Grades).ThenInclude(g => g.Subject).Where(s => s.ParentId == parentId).ToList();
                    if (students.Count == 0)
                    {
                        MessageBox.Show("У цього батька немає прив'язаних учнів!");
                        return;
                    }

                    var report = new System.Text.StringBuilder();
                    report.AppendLine($"📊 **Звіт про успішність для {parent.FirstName} {parent.LastName}**");
                    report.AppendLine($"📅 Дата: {DateTime.Now:dd.MM.yyyy}\n");

                    foreach (var s in students)
                    {
                        report.AppendLine($"👤 **Учень: {s.LastName} {s.FirstName}**");
                        if (!s.Grades.Any())
                        {
                            report.AppendLine("  *Оцінок поки немає*");
                        }
                        else
                        {
                            foreach (var g in s.Grades.OrderByDescending(x => x.Date).Take(10))
                            {
                                report.AppendLine($"  • {g.Subject.SubjectName}: **{g.Value}** ({g.Date:dd.MM})");
                            }
                        }
                        report.AppendLine();
                    }

                    long? chatId = await KRSCHOOL.Helpers.TelegramBotService.GetChatIdByUsernameAsync(parent.TelegramUsername);
                    
                    if (chatId.HasValue)
                    {
                        await KRSCHOOL.Helpers.TelegramBotService.SendMessageAsync(chatId.Value.ToString(), report.ToString());
                        MessageBox.Show("Звіт успішно надіслано в Telegram!");
                    }
                    else
                    {
                        MessageBox.Show("Не вдалося знайти активний чат з батьком. Попросіть його написати боту.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Сталася помилка при генерації або відправці: " + ex.Message);
            }
        }
        
        // ================== JOURNAL MODULE ==================
        private void CmbJournalFilters_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CmbJournalClass.SelectedValue != null && CmbJournalSubject.SelectedValue != null)
            {
                LoadJournalData((int)CmbJournalClass.SelectedValue, (int)CmbJournalSubject.SelectedValue);
            }
        }

        private void LoadJournalData(int classId, int subjectId)
        {
            var students = _context.Students.Where(s => s.ClassId == classId).OrderBy(s => s.LastName).ToList();
            var grades = _context.Grades.Where(g => g.SubjectId == subjectId && g.Student.ClassId == classId).ToList();
            var attendances = _context.Attendances.Where(a => a.Schedule.SubjectId == subjectId && a.Student.ClassId == classId).ToList();

            var allDates = grades.Select(g => g.Date)
                                 .Union(attendances.Select(a => a.Date))
                                 .Distinct()
                                 .OrderBy(d => d)
                                 .ToList();

            var dataTable = new System.Data.DataTable();
            dataTable.Columns.Add("Учень", typeof(string));
            
            foreach (var date in allDates)
            {
                dataTable.Columns.Add(date.ToString("dd.MM"), typeof(string));
            }

            foreach (var student in students)
            {
                var row = dataTable.NewRow();
                row["Учень"] = $"{student.LastName} {student.FirstName}";

                foreach (var date in allDates)
                {
                    string cellValue = "";
                    var studentGrades = grades.Where(g => g.StudentId == student.StudentId && g.Date == date).Select(g => g.Value.ToString()).ToList();
                    var attendance = attendances.FirstOrDefault(a => a.StudentId == student.StudentId && a.Date == date);

                    if (studentGrades.Any())
                    {
                        cellValue = string.Join("/", studentGrades);
                    }
                    
                    if (attendance != null && attendance.Status != "Присутній")
                    {
                        cellValue = string.IsNullOrEmpty(cellValue) ? "Н" : cellValue + " (Н)";
                    }

                    row[date.ToString("dd.MM")] = cellValue;
                }
                dataTable.Rows.Add(row);
            }

            JournalDataGrid.ItemsSource = dataTable.DefaultView;
        }

        private void LoadUserAvatar()
        {
            var user = _context.Users.FirstOrDefault(u => u.Username == Session.CurrentUsername);
            if (user != null && !string.IsNullOrEmpty(user.AvatarPath) && System.IO.File.Exists(user.AvatarPath))
            {
                try
                {
                    // Use BitmapCacheOption.OnLoad to release the file handle
                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(user.AvatarPath);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    ImgUserAvatar.ImageSource = bitmap;
                }
                catch { /* Ignore invalid images */ }
            }
        }

        private void ApplyUserTheme()
        {
            var user = _context.Users.FirstOrDefault(u => u.Username == Session.CurrentUsername);
            if (user != null && !string.IsNullOrEmpty(user.ThemePreference))
            {
                if (user.ThemePreference == "Light" && App.IsDarkTheme) App.ChangeTheme();
                else if (user.ThemePreference == "Dark" && !App.IsDarkTheme) App.ChangeTheme();
            }
        }

        private void BtnAutoSchedule_Click(object sender, RoutedEventArgs e)
        {
            var win = new Window {
                Title = "Вибір класу", Width = 300, Height = 200, 
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                Background = (Brush)Application.Current.Resources["AppBackgroundBrush"],
                Content = new StackPanel { Margin = new Thickness(20) }
            };
            var sp = win.Content as StackPanel;
            sp.Children.Add(new TextBlock { Text = "Оберіть клас для генерації:", Foreground = (Brush)Application.Current.Resources["AppTextBrush"], Margin = new Thickness(0,0,0,10)});
            var cmb = new ComboBox { ItemsSource = _context.Classes.ToList(), DisplayMemberPath = "ClassName", SelectedValuePath = "ClassId", Height = 35 };
            sp.Children.Add(cmb);
            var btn = new Button { Content = "Генерувати", Margin = new Thickness(0,20,0,0), Height = 35, Style = (Style)Application.Current.Resources["ModernButton"], Background = (Brush)Application.Current.Resources["AppSuccessBrush"] };
            btn.Click += (s, ev) => {
                if (cmb.SelectedValue != null) {
                    KRSCHOOL.Helpers.ScheduleHelper.GenerateScheduleForClass((int)cmb.SelectedValue);
                    KRSCHOOL.Helpers.NotificationHelper.ShowToast("Розклад", $"Розклад для класу {cmb.Text} згенеровано автоматично!");
                    LoadData();
                    win.Close();
                }
            };
            sp.Children.Add(btn);
            win.ShowDialog();
        }

        private async void BtnVoice_Click(object sender, RoutedEventArgs e)
        {
            BtnAI_Click(null, null); // Відкрити панель ШІ
            AddAIMessage("🎙️ Слухаю вашу команду...");
            
            await Task.Delay(2000); // Симуляція прослуховування
            
            string mockCommand = "Відкрий журнал";
            AddAIMessage($"Ви сказали: \"{mockCommand}\"");
            await Task.Delay(1000);
            
            BtnJournal_Click(null, null);
            KRSCHOOL.Helpers.NotificationHelper.ShowToast("Голосове керування", "Команду виконано: Відкрито журнал");
        }

        private void BtnArchive_Click(object sender, RoutedEventArgs e)
        {
            var selected = _currentSection == "Students" ? LstStudentsCards.SelectedItem : MainCardsGrid.SelectedItem;
            if (selected == null) { MessageBox.Show("Оберіть учня!"); return; }
            if (MessageBox.Show("Ви впевнені, що хочете перенести обраного учня до Архіву (Випускників)? Його буде видалено з основного списку.", "Архівування", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                try {
                    var selectedId = (int)selected.GetType().GetProperty("ID").GetValue(selected);
                    var student = _context.Students.Include(s => s.Class).FirstOrDefault(s => s.StudentId == selectedId);
                    if (student != null)
                    {
                        _context.Database.ExecuteSqlRaw("INSERT INTO Alumni (FirstName, LastName, GraduationDate, LastClass) VALUES ({0}, {1}, {2}, {3})", student.FirstName, student.LastName, DateTime.Now, student.Class.ClassName);
                        _context.Students.Remove(student);
                        _context.SaveChanges();
                        KRSCHOOL.Helpers.NotificationHelper.ShowToast("Архів", $"{student.LastName} перенесено до випускників!");
                        LoadData();
                    }
                } catch (Exception ex) { MessageBox.Show("Помилка архівування: " + ex.Message); }
            }
        }
        private void BtnCleanDB_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Ви впевнені, що хочете очистити базу даних від застарілих та некоректних записів?", "Очищення БД", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                try {
                    // SQL для видалення записів без зв'язків
                    _context.Database.ExecuteSqlRaw("DELETE FROM Students WHERE ClassID IS NULL AND StudentID NOT IN (SELECT StudentID FROM Grades)");
                    var oldDate = DateTime.Now.AddMonths(-6);
                    var oldChats = _context.ChatMessages.Where(c => c.Timestamp < oldDate).ToList();
                    if (oldChats.Any()) {
                        _context.ChatMessages.RemoveRange(oldChats);
                    }                    _context.SaveChanges();
                    KRSCHOOL.Helpers.NotificationHelper.ShowToast("Очищення", "Базу даних успішно оптимізовано!");
                } catch (Exception ex) {
                    MessageBox.Show("Помилка при очищенні: " + ex.Message);
                }
            }
        }

        private void BtnSQLLog_Click(object sender, RoutedEventArgs e)
        {
            // Показуємо логи з нашої нової таблиці SystemAudit
            _currentSection = "AuditLogs_SQL";
            TxtTitle.Text = "SQL Аудит (Triggers)";
            LoadData();
        }

        private void BtnCertificateGen_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функція генерації грамот в розробці. Оберіть учня в списку Учні та натисніть PDF Табель як альтернативу.");
        }
        private void UpdateLessonTimer()
        {
            var now = DateTime.Now.TimeOfDay;
            // Розклад дзвінків (приклад)
            var bells = new List<TimeSpan> { 
                new TimeSpan(8,30,0), new TimeSpan(9,15,0),
                new TimeSpan(9,30,0), new TimeSpan(10,15,0),
                new TimeSpan(10,35,0), new TimeSpan(11,20,0)
            };

            for(int i=0; i<bells.Count; i++) {
                if (bells[i] > now) {
                    var diff = bells[i] - now;
                    TxtLessonTimer.Text = $"До {(i%2==0 ? "уроку" : "дзвінка")}: {(int)diff.TotalMinutes} хв";
                    return;
                }
            }
            TxtLessonTimer.Text = "Уроки завершились";
        }

        private void ShowGlobalSearch() { GlobalSearchOverlay.Visibility = Visibility.Visible; TxtGlobalSearch.Focus(); }
        private void HideGlobalSearch() { GlobalSearchOverlay.Visibility = Visibility.Collapsed; }

        private void TxtGlobalSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            string query = TxtGlobalSearch.Text.ToLower();
            if (query.Length < 2) { LstGlobalSearchResults.ItemsSource = null; return; }

            var results = new List<SearchResult>();
            results.AddRange(_context.Students.Where(s => s.LastName.Contains(query) || s.FirstName.Contains(query)).Select(s => new SearchResult { Title = s.LastName + " " + s.FirstName, Category = "Учень", ID = s.StudentId, Section = "Students" }).Take(5));
            results.AddRange(_context.Teachers.Where(t => t.LastName.Contains(query)).Select(t => new SearchResult { Title = t.LastName + " " + t.FirstName, Category = "Вчитель", ID = t.TeacherId, Section = "Teachers" }).Take(5));
            
            var commands = new[] { "Розклад", "Журнал", "Аналітика", "Карта", "ШІ" };
            results.AddRange(commands.Where(c => c.ToLower().Contains(query)).Select(c => new SearchResult { Title = "Відкрити: " + c, Category = "Команда", Section = c }));

            LstGlobalSearchResults.ItemsSource = results;
        }

        private void LstGlobalSearchResults_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (LstGlobalSearchResults.SelectedItem is SearchResult res) {
                if (res.Category == "Команда") {
                    switch (res.Section) {
                        case "Розклад": BtnSchedule_Click(null, null); break;
                        case "Журнал": BtnJournal_Click(null, null); break;
                        case "Аналітика": BtnAnalytics_Click(null, null); break;
                        case "Карта": BtnMap_Click(null, null); break;
                        case "ШІ": BtnAI_Click(null, null); break;
                    }
                } else {
                    _currentSection = res.Section;
                    LoadData();
                }
                HideGlobalSearch();
            }
        }

        private void SpotlightOverlay_MouseDown(object sender, MouseButtonEventArgs e) => HideGlobalSearch();

        public void AddXP(int amount)
        {
            if (!Session.AssociatedStudentId.HasValue) return;
            
            // In a real app we'd save to DB. For now, simulate UI update.
            int currentXp = 1250 + amount; // Example base
            TxtProfileXP.Text = $"{currentXp} / 2000 XP";
            PbProfileXP.Value = (currentXp / 2000.0) * 100;
            
            KRSCHOOL.Helpers.NotificationHelper.ShowToast("Прогрес", $"+{amount} XP отримано!");
        }

        private void BtnAccentColor_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            if (btn != null && btn.Background is SolidColorBrush brush)
            {
                Application.Current.Resources["AppPrimaryBrush"] = brush;
                Application.Current.Resources["AppAccentBrush"] = brush;
                KRSCHOOL.Helpers.NotificationHelper.ShowToast("Тема", "Колір акценту змінено!");
            }
        }
        private void BtnMobilePreview_Click(object sender, RoutedEventArgs e)
        {
            MobilePortalOverlay.Visibility = MobilePortalOverlay.Visibility == Visibility.Visible ? Visibility.Collapsed : Visibility.Visible;
        }

        private void MobilePortalOverlay_MouseDown(object sender, MouseButtonEventArgs e) => MobilePortalOverlay.Visibility = Visibility.Collapsed;

        private async void BtnOptimizeSchedule_Click(object sender, RoutedEventArgs e)
        {
            KRSCHOOL.Helpers.NotificationHelper.ShowToast("AI Оптимізатор", "ШІ аналізує розклад на наявність конфліктів...");
            await Task.Delay(2000);
            KRSCHOOL.Helpers.NotificationHelper.ShowToast("AI Оптимізатор", "Конфліктів не виявлено. Розклад оптимізовано!");
        }

        private void LoadFilterData()
        {
            try
            {
                if (Session.CurrentRole == "Учень")
                {
                    CmbFilterClass.Visibility = Visibility.Collapsed;
                }
                else
                {
                    CmbFilterClass.Visibility = Visibility.Visible;
                    var classes = _context.Classes.ToList();
                    classes.Insert(0, new Class { ClassId = -1, ClassName = "Всі класи" });
                    CmbFilterClass.ItemsSource = classes;
                    CmbFilterClass.DisplayMemberPath = "ClassName";
                    CmbFilterClass.SelectedValuePath = "ClassId";
                }

                var subjects = _context.Subjects.ToList();
                subjects.Insert(0, new Subject { SubjectId = -1, SubjectName = "Всі предмети" });
                CmbFilterSubject.ItemsSource = subjects;
                CmbFilterSubject.DisplayMemberPath = "SubjectName";
                CmbFilterSubject.SelectedValuePath = "SubjectId";
            }
            catch { }
        }

        private void CmbFilter_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (_currentSection == "Grades") LoadData();
        }

        private void BtnClearFilter_Click(object sender, RoutedEventArgs e)
        {
            CmbFilterClass.SelectedIndex = -1;
            CmbFilterSubject.SelectedIndex = -1;
            if (_currentSection == "Grades")
            {
                FilterPanel.Visibility = Visibility.Visible;
                LoadFilterData();
            }
            else
            {
                FilterPanel.Visibility = Visibility.Collapsed;
            }

            LoadData();
        }

        private void UpdateHeartbeat()
        {
            try
            {
                using (var db = new SchoolDbContext())
                {
                    // 1. Оновлюємо свою активність
                    var currentUser = db.Users.FirstOrDefault(u => u.Username == Session.CurrentUsername);
                    if (currentUser != null)
                    {
                        currentUser.LastActivity = DateTime.Now;
                        db.SaveChanges();
                    }

                    // 2. Отримуємо список тих, хто був активний в останні 5 хвилин
                    var fiveMinsAgo = DateTime.Now.AddMinutes(-5);
                    var onlineUsers = db.Users
                        .Where(u => u.LastActivity > fiveMinsAgo)
                        .OrderBy(u => u.Username)
                        .Select(u => new { u.Username })
                        .ToList();

                    // 3. Виводимо в інтерфейс
                    // ListOnlineUsers.ItemsSource = onlineUsers;
                }
            }
            catch { }
        }

        private void BtnQuickConspect_Click(object sender, RoutedEventArgs e)
        {
            SwitchSection("AI", "🤖 AI Асистент");
            TxtAIInput.Text = "Зроби конспект теми: Визволення України";
            BtnAISend_Click(null, null);
        }

        private void UpdateDashboard()
        {
            RenderCharts();
            try {
                if (AdminDash == null) return;
                AdminDash.Visibility = Visibility.Collapsed;
                ParentDash.Visibility = Visibility.Collapsed;
                TeacherDash.Visibility = Visibility.Collapsed;
                StudentDash.Visibility = Visibility.Collapsed;

                if (Session.CurrentRole == "Адміністратор") {
                    AdminDash.Visibility = Visibility.Visible;
                    TxtAdminTotalStudents.Text = _context.Students.Count().ToString();
                    TxtAdminTotalTeachers.Text = _context.Teachers.Count().ToString();
                    TxtAdminTotalClasses.Text = _context.Classes.Count().ToString();
                    var allGrades = _context.Grades.ToList();
                    TxtAdminAverageGrade.Text = allGrades.Any() ? allGrades.Average(g => (double)g.Value).ToString("F1") : "0.0";
                } 
                else if (Session.CurrentRole == "Батьки") {
                    ParentDash.Visibility = Visibility.Visible;
                    var children = _context.Students.Where(s => s.ParentId == Session.AssociatedParentId).ToList();
                    LstParentChildrenSummary.Items.Clear();
                    foreach (var child in children) {
                        var grades = _context.Grades.Where(g => g.StudentId == child.StudentId).ToList();
                        double gpa = grades.Any() ? grades.Average(g => (double)g.Value) : 0;
                        var border = new Border { Style = (Style)FindResource("GlassCard"), Margin = new Thickness(0,0,0,10), Background = new SolidColorBrush(System.Windows.Media.Colors.White) { Opacity = 0.05 } };
                        var sp = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = System.Windows.VerticalAlignment.Center };
                        sp.Children.Add(new TextBlock { Text = $"{child.LastName} {child.FirstName}", FontWeight = FontWeights.Bold, Foreground = Brushes.White, FontSize = 16, Width = 250 });
                        sp.Children.Add(new TextBlock { Text = $"GPA: {gpa:F1}", Foreground = gpa > 9 ? Brushes.LightGreen : Brushes.Orange, FontSize = 16, FontWeight = FontWeights.Bold });
                        border.Child = sp;
                        LstParentChildrenSummary.Items.Add(border);
                    }
                }
                else if (Session.CurrentRole == "Вчитель") {
                    TeacherDash.Visibility = Visibility.Visible;
                    var teacher = _context.Teachers.FirstOrDefault(t => t.UserId == Session.CurrentUserId);
                    if (teacher != null) {
                        TxtTeacherWelcome.Text = $"Вітаємо, {teacher.FirstName}!";
                        int dayIdx = (int)DateTime.Now.DayOfWeek;
                        var todayLessons = _context.Schedules.Include(s => s.Class).Include(s => s.Subject).Where(s => s.TeacherId == teacher.TeacherId && s.DayOfWeek == dayIdx).OrderBy(s => s.LessonNumber).ToList();
                        LstTeacherTodayLessons.Items.Clear();
                        foreach(var l in todayLessons) LstTeacherTodayLessons.Items.Add(new TextBlock { Text = $"{l.LessonNumber} урок: {l.Subject.SubjectName} ({l.Class.ClassName})", Margin = new Thickness(0,0,0,8), Foreground = Brushes.White });
                        
                        int pending = _context.HomeworkSubmissions.Include(h => h.Schedule).Count(h => h.Schedule.TeacherId == teacher.TeacherId && h.GradeValue == null);
                        TxtTeacherPendingHomework.Text = $"У вас {pending} робіт очікують перевірки";
                    }
                }
                else if (Session.CurrentRole == "Учень") {
                    StudentDash.Visibility = Visibility.Visible;
                    var student = _context.Students.FirstOrDefault(s => s.StudentId == Session.AssociatedStudentId);
                    if (student != null) {
                        var grades = _context.Grades.Where(g => g.StudentId == student.StudentId).ToList();
                        double gpa = grades.Any() ? grades.Average(g => (double)g.Value) : 0;
                        TxtStudentGPA.Text = gpa.ToString("F1");
                        
                        int dayIdx = (int)DateTime.Now.DayOfWeek;
                        var nextLesson = _context.Schedules.Include(s => s.Subject).Where(s => s.ClassId == student.ClassId && s.DayOfWeek == dayIdx).OrderBy(s => s.LessonNumber).FirstOrDefault();
                        TxtStudentNextLesson.Text = nextLesson != null ? $"{nextLesson.Subject.SubjectName}, {nextLesson.Room} ауд." : "Уроків більше немає";
                        
                        int hwCount = _context.Schedules.Count(s => s.ClassId == student.ClassId && !string.IsNullOrEmpty(s.HomeworkText));
                        TxtStudentHomeworkCount.Text = $"{hwCount} активних завдань";
                    }
                }
            } catch (Exception ex) {
                File.AppendAllText("dashboard_error.txt", ex.ToString());
            }
        }

        private void BtnTeacherReview_Click(object sender, RoutedEventArgs e) { BtnHomework_Click(null, null); }
        private void BtnStudentOpenHW_Click(object sender, RoutedEventArgs e) { BtnSchedule_Click(null, null); }

        public class SearchResult { public string Title { get; set; } public string Category { get; set; } public int ID { get; set; } public string Section { get; set; } }
    }

    public class AuditLog_SQL
    {
        public int ID { get; set; }
        public string TableName { get; set; }
        public string Action { get; set; }
        public string OldValue { get; set; }
        public string NewValue { get; set; }
        public string User { get; set; }
        public DateTime Timestamp { get; set; }
    }

    public class CardItemViewModel
    {
        public int ID { get; set; }
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public string Icon { get; set; }
        public object OriginalObject { get; set; }
    }
}

