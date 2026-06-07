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
                using (var ctx = new SchoolDbContext())
                {
                    var log = new AuditLog
                    {
                        UserId = Session.CurrentUserId > 0 ? Session.CurrentUserId : null,
                        Action = action,
                        Details = details,
                        Timestamp = DateTime.Now
                    };
                    ctx.AuditLogs.Add(log);
                    ctx.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                System.IO.File.AppendAllText("error.log", $"{DateTime.Now}: Audit Log Error: {ex.Message}\n");
            }
        }
    }
}
