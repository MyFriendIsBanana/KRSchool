USE [master];
GO

-- Перевіряємо та видаляємо існуючу базу для чистого запуску скрипта
IF DB_ID('SchoolDB_v2') IS NOT NULL
BEGIN
    ALTER DATABASE [SchoolDB_v2] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [SchoolDB_v2];
END
GO

CREATE DATABASE [SchoolDB_v2];
GO

USE [SchoolDB_v2];
GO

-- 1. USERS
CREATE TABLE Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(256) NOT NULL,
    RoleName NVARCHAR(50) NOT NULL, -- 'Admin', 'Teacher', 'Student', 'Parent'
    IsActive BIT NOT NULL DEFAULT 1,
    TelegramChatId NVARCHAR(50) NULL,
    LastActivity DATETIME NULL,
    AvatarPath NVARCHAR(255) NULL,
    ThemePreference NVARCHAR(20) NULL
);

-- 2. TEACHERS
CREATE TABLE Teachers (
    TeacherID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL UNIQUE,
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    Phone NVARCHAR(20) NULL,
    Email NVARCHAR(100) NULL,
    CONSTRAINT FK_Teachers_Users FOREIGN KEY (UserID) REFERENCES Users(UserID) ON DELETE CASCADE
);

-- 3. CLASSES
CREATE TABLE Classes (
    ClassID INT IDENTITY(1,1) PRIMARY KEY,
    ClassName NVARCHAR(10) NOT NULL UNIQUE, -- e.g. "10-A"
    EntryYear INT NOT NULL,
    ClassTeacherID INT NULL,
    CONSTRAINT FK_Classes_Teachers FOREIGN KEY (ClassTeacherID) REFERENCES Teachers(TeacherID) ON DELETE SET NULL
);

-- 4. STUDENTS
CREATE TABLE Students (
    StudentID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL UNIQUE,
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    DateOfBirth DATE NOT NULL,
    ClassID INT NULL,
    ParentName NVARCHAR(100) NULL,
    ParentPhone NVARCHAR(20) NULL,
    ParentTelegram NVARCHAR(50) NULL,
    ParentTelegramChatId NVARCHAR(50) NULL,
    CONSTRAINT FK_Students_Users FOREIGN KEY (UserID) REFERENCES Users(UserID) ON DELETE CASCADE,
    CONSTRAINT FK_Students_Classes FOREIGN KEY (ClassID) REFERENCES Classes(ClassID) ON DELETE SET NULL
);

-- 5. SUBJECTS
CREATE TABLE Subjects (
    SubjectID INT IDENTITY(1,1) PRIMARY KEY,
    SubjectName NVARCHAR(100) NOT NULL UNIQUE
);

-- 6. SCHEDULE
CREATE TABLE Schedule (
    ScheduleID INT IDENTITY(1,1) PRIMARY KEY,
    ClassID INT NOT NULL,
    SubjectID INT NOT NULL,
    TeacherID INT NOT NULL,
    DayOfWeek INT NOT NULL CHECK (DayOfWeek BETWEEN 1 AND 7), -- 1 = Monday, 7 = Sunday
    LessonNumber INT NOT NULL CHECK (LessonNumber > 0),
    Room NVARCHAR(20) NULL,
    CONSTRAINT FK_Schedule_Classes FOREIGN KEY (ClassID) REFERENCES Classes(ClassID) ON DELETE CASCADE,
    CONSTRAINT FK_Schedule_Subjects FOREIGN KEY (SubjectID) REFERENCES Subjects(SubjectID) ON DELETE CASCADE,
    CONSTRAINT FK_Schedule_Teachers FOREIGN KEY (TeacherID) REFERENCES Teachers(TeacherID)
);

-- 7. GRADES
CREATE TABLE Grades (
    GradeID INT IDENTITY(1,1) PRIMARY KEY,
    StudentID INT NOT NULL,
    SubjectID INT NOT NULL,
    TeacherID INT NOT NULL,
    Date DATE NOT NULL,
    Value INT NOT NULL CHECK (Value BETWEEN 1 AND 12),
    GradeType NVARCHAR(50) NULL, -- 'За урок', 'Контрольна', 'Семестрова'
    CONSTRAINT FK_Grades_Students FOREIGN KEY (StudentID) REFERENCES Students(StudentID) ON DELETE CASCADE,
    CONSTRAINT FK_Grades_Subjects FOREIGN KEY (SubjectID) REFERENCES Subjects(SubjectID) ON DELETE CASCADE,
    CONSTRAINT FK_Grades_Teachers FOREIGN KEY (TeacherID) REFERENCES Teachers(TeacherID)
);
