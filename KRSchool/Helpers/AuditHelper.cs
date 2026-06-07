using System;
using KRSCHOOL.Models;

namespace KRSCHOOL.Helpers
{
    public static class AuditHelper
    {
        public static void LogAction(string action, string details)
        {
            try
            {
                System.IO.File.AppendAllText("audit.log", $"{DateTime.Now}: User {Session.CurrentUserId} - {action}: {details}\n");
            }
            catch (Exception ex)
            {
                System.IO.File.AppendAllText("error.log", $"{DateTime.Now}: Audit Log Error: {ex.Message}\n");
            }
        }
    }
}
