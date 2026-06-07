using System;
using System.IO;

namespace KRSCHOOL.Helpers
{
    public static class PathHelper
    {
        // Ім'я вашого ПК-сервера
        private const string ServerName = "Toshik";
        
        // Базові мережеві шляхи
        public static string HomeworksDir => $@"\\{ServerName}\Homeworks\";
        public static string SubmissionsDir => $@"\\{ServerName}\HomeworkSubmissions\";
        public static string AvatarsDir => $@"\\{ServerName}\Avatars\";

        public static void EnsureDirectoriesExist()
        {
            try
            {
                if (!Directory.Exists(HomeworksDir)) Directory.CreateDirectory(HomeworksDir);
                if (!Directory.Exists(SubmissionsDir)) Directory.CreateDirectory(SubmissionsDir);
                if (!Directory.Exists(AvatarsDir)) Directory.CreateDirectory(AvatarsDir);
            }
            catch (Exception ex)
            {
                // На клієнтських ПК ми не можемо створювати папки на сервері без прав, 
                // тому сервер повинен створити їх сам спочатку.
                System.Diagnostics.Debug.WriteLine("Помилка перевірки мережевих папок: " + ex.Message);
            }
        }
    }
}
