using System;
using System.Collections.Generic;
using System.Linq;
using KRSCHOOL.Models;

namespace KRSCHOOL.Helpers
{
    public static class ScheduleHelper
    {
        public static void GenerateScheduleForClass(int classId)
        {
            using (var db = new SchoolDbContext())
            {
                var subjects = db.Subjects.ToList();
                var teachers = db.Teachers.ToList();
                
                if (!subjects.Any() || !teachers.Any()) return;

                // Видаляємо старий розклад для цього класу
                var existing = db.Schedules.Where(s => s.ClassId == classId).ToList();
                db.Schedules.RemoveRange(existing);
                db.SaveChanges();

                Random rnd = new Random();
                
                // Генеруємо на 5 робочих днів
                for (int day = 1; day <= 5; day++)
                {
                    // По 5-7 уроків на день
                    int lessonsCount = rnd.Next(5, 8);
                    for (int lessonNum = 1; lessonNum <= lessonsCount; lessonNum++)
                    {
                        var subject = subjects[rnd.Next(subjects.Count)];
                        
                        // Знаходимо вчителя, який не зайнятий у цей час
                        var availableTeachers = teachers.Where(t => !db.Schedules.Any(s => 
                            s.TeacherId == t.TeacherId && 
                            s.DayOfWeek == day && 
                            s.LessonNumber == lessonNum)).ToList();

                        if (availableTeachers.Any())
                        {
                            var teacher = availableTeachers[rnd.Next(availableTeachers.Count)];
                            
                            db.Schedules.Add(new Schedule
                            {
                                ClassId = classId,
                                SubjectId = subject.SubjectId,
                                TeacherId = teacher.TeacherId,
                                DayOfWeek = day,
                                LessonNumber = lessonNum,
                                Room = (rnd.Next(1, 5) * 100 + rnd.Next(1, 30)).ToString()
                            });
                            // Зберігаємо проміжно, щоб доступність вчителів оновлювалась
                            db.SaveChanges();
                        }
                    }
                }
            }
        }
    }
}
