using System.Windows;
using Microsoft.EntityFrameworkCore;
using KRSCHOOL.Models;
using System;
using System.IO;

namespace KRSCHOOL
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static bool IsDarkTheme { get; private set; } = true;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            
            AppDomain.CurrentDomain.UnhandledException += (s, ev) => {
                File.AppendAllText("crash.log", $"Unhandled: {ev.ExceptionObject}\n");
            };
            Application.Current.DispatcherUnhandledException += (s, ev) => {
                File.AppendAllText("crash.log", $"Dispatcher: {ev.Exception}\n");
                ev.Handled = false;
            };

            // Р†РЅС–С†С–Р°Р»С–Р·Р°С†С–СЏ Р‘Р” РїРµСЂРµРґ РІС–РґРєСЂРёС‚С‚СЏРј Р±СѓРґСЊ-СЏРєРёС… РІС–РєРѕРЅ
            try {
                using (var context = new SchoolDbContext())
                {
                    context.Database.EnsureCreated();
                }
                
                // System Seeding for New Database
                try {
                    using (var ctx = new SchoolDbContext()) {
                        // Ensure Roles exist
                        if (!ctx.Roles.Any()) {
                            ctx.Roles.Add(new Role { RoleName = "РђРґРјС–РЅС–СЃС‚СЂР°С‚РѕСЂ" }); // ID 1
                            ctx.Roles.Add(new Role { RoleName = "Р’С‡РёС‚РµР»СЊ" });       // ID 2
                            ctx.Roles.Add(new Role { RoleName = "РЈС‡РµРЅСЊ" });         // ID 3
                            ctx.Roles.Add(new Role { RoleName = "Р‘Р°С‚СЊРєРё" });        // ID 4
                            ctx.SaveChanges();
                        }
                        
                        // Ensure Superadmin exists (password: 12345)
                        if (!ctx.Users.Any(u => u.Username == "superadmin")) {
                            var admin = new User {
                                Username = "superadmin",
                                PasswordHash = "5994471abb01112afcc18159f6cc74b4f511b99806da59b3caf5a9c173cacfc5", // SHA256 of 12345
                                RoleId = 1,
                                IsActive = true
                            };
                            ctx.Users.Add(admin);
                            ctx.SaveChanges();
                        }
                    }
                } catch (Exception ex) {
                    File.AppendAllText("seed_error.log", DateTime.Now + ": " + ex.Message + "\n");
                }
                KRSCHOOL.Helpers.TelegramBotService.StartBot();
            } catch (Exception ex) { 
                File.AppendAllText("error.log", "App Start Error: " + ex.Message + "\n"); 
                MessageBox.Show("РџРѕРјРёР»РєР° С–РЅС–С†С–Р°Р»С–Р·Р°С†С–С— Р‘Р”: " + ex.Message);
            }
        }

        protected override void OnExit(ExitEventArgs e)
        {
            KRSCHOOL.Helpers.TelegramBotService.StopBot();
            base.OnExit(e);
        }

        public static void SetTheme(bool isDark)
        {
            if (IsDarkTheme == isDark && Application.Current.Resources.MergedDictionaries.Any(d => d.Source != null && (d.Source.OriginalString.Contains("DarkTheme") || d.Source.OriginalString.Contains("LightTheme")))) 
                return;

            IsDarkTheme = isDark;
            var newTheme = isDark ? "pack://application:,,,/Themes/DarkTheme.xaml" : "pack://application:,,,/Themes/LightTheme.xaml";
            var uri = new System.Uri(newTheme, System.UriKind.RelativeOrAbsolute);

            ResourceDictionary? oldTheme = null;
            foreach (var dict in Application.Current.Resources.MergedDictionaries)
            {
                if (dict.Source != null && (dict.Source.OriginalString.Contains("DarkTheme") || dict.Source.OriginalString.Contains("LightTheme")))
                {
                    oldTheme = dict;
                    break;
                }
            }

            if (oldTheme != null)
            {
                int index = Application.Current.Resources.MergedDictionaries.IndexOf(oldTheme);
                Application.Current.Resources.MergedDictionaries[index] = new ResourceDictionary() { Source = uri };
            }
            else
            {
                Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary() { Source = uri });
            }
        }

        public static async void ChangeTheme()
        {
            SetTheme(!IsDarkTheme);
            
            // Fade effect
            foreach (Window window in Application.Current.Windows)
            {
                var fade = new System.Windows.Media.Animation.DoubleAnimation(0.6, 1, TimeSpan.FromMilliseconds(300));
                window.BeginAnimation(Window.OpacityProperty, fade);
            }
        }
    }

}

