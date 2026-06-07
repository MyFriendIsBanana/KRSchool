USE [SchoolDB_v2];
GO

-- 1. USERS
-- Адміни
INSERT INTO Users (Username, PasswordHash, RoleName) VALUES (N'admin', N'5994471abb01112afcc18159f6cc74b4f511b99806da59b3caf5a9c173cacfc5', N'Admin'); -- password: 12345
-- Вчителі
INSERT INTO Users (Username, PasswordHash, RoleName) VALUES 
(N'teacher1', N'5994471abb01112afcc18159f6cc74b4f511b99806da59b3caf5a9c173cacfc5', N'Teacher'),
(N'teacher2', N'5994471abb01112afcc18159f6cc74b4f511b99806da59b3caf5a9c173cacfc5', N'Teacher'),
(N'teacher3', N'5994471abb01112afcc18159f6cc74b4f511b99806da59b3caf5a9c173cacfc5', N'Teacher');
-- Учні
INSERT INTO Users (Username, PasswordHash, RoleName) VALUES 
(N'student1', N'5994471abb01112afcc18159f6cc74b4f511b99806da59b3caf5a9c173cacfc5', N'Student'),
(N'student2', N'5994471abb01112afcc18159f6cc74b4f511b99806da59b3caf5a9c173cacfc5', N'Student'),
(N'student3', N'5994471abb01112afcc18159f6cc74b4f511b99806da59b3caf5a9c173cacfc5', N'Student');

-- 2. TEACHERS
INSERT INTO Teachers (UserID, FirstName, LastName, Phone, Email) VALUES 
(2, N'Іван', N'Петренко', N'0991234567', N'petrenko@school.com'),
(3, N'Олена', N'Коваленко', N'0981234567', N'kovalenko@school.com'),
(4, N'Марія', N'Іваненко', N'0671234567', N'ivanenko@school.com');

-- 3. CLASSES
INSERT INTO Classes (ClassName, EntryYear, ClassTeacherID) VALUES 
(N'10-А', 2023, 1),
(N'10-Б', 2023, 2);

-- 4. STUDENTS
INSERT INTO Students (UserID, FirstName, LastName, DateOfBirth, ClassID, ParentName, ParentPhone, ParentTelegram) VALUES 
(5, N'Олексій', N'Сидоренко', '2008-05-15', 1, N'Сергій Сидоренко', N'0950001122', N'@serg_sydorenko'),
(6, N'Анна', N'Мельник', '2008-08-20', 1, N'Марія Мельник', N'0950001133', N'@mary_melnyk'),
(7, N'Дмитро', N'Бойко', '2008-11-10', 2, N'Олександр Бойко', N'0950001144', NULL);

-- 5. SUBJECTS
INSERT INTO Subjects (SubjectName) VALUES 
(N'Математика'), (N'Фізика'), (N'Інформатика'), (N'Англійська мова'), (N'Історія');

-- 6. SCHEDULE
INSERT INTO Schedule (ClassID, SubjectID, TeacherID, DayOfWeek, LessonNumber, Room) VALUES 
(1, 1, 1, 1, 1, N'204'),
(1, 2, 2, 1, 2, N'305'),
(1, 3, 3, 1, 3, N'102'),
(2, 1, 1, 1, 1, N'204'),
(2, 4, 2, 1, 2, N'209');

-- 7. GRADES
INSERT INTO Grades (StudentID, SubjectID, TeacherID, Date, Value, GradeType) VALUES 
(1, 1, 1, '2023-09-15', 10, N'За урок'),
(1, 2, 2, '2023-09-16', 9, N'Контрольна'),
(2, 1, 1, '2023-09-15', 11, N'За урок'),
(3, 4, 2, '2023-09-18', 8, N'За урок');
