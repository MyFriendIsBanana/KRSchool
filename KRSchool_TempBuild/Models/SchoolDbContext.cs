using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace KRSCHOOL.Models;

public partial class SchoolDbContext : DbContext
{
    public SchoolDbContext()
    {
    }

    public SchoolDbContext(DbContextOptions<SchoolDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Attendance> Attendances { get; set; }

    public virtual DbSet<Class> Classes { get; set; }

    public virtual DbSet<Club> Clubs { get; set; }

    public virtual DbSet<Grade> Grades { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Schedule> Schedules { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    public virtual DbSet<Subject> Subjects { get; set; }

    public virtual DbSet<Teacher> Teachers { get; set; }

    public virtual DbSet<User> Users { get; set; }
    public virtual DbSet<ChatMessage> ChatMessages { get; set; }
    public virtual DbSet<Test> Tests { get; set; }
    public virtual DbSet<TestQuestion> TestQuestions { get; set; }
    public virtual DbSet<TestOption> TestOptions { get; set; }
    public virtual DbSet<StudentTestResult> StudentTestResults { get; set; }
    public virtual DbSet<Achievement> Achievements { get; set; }
    public virtual DbSet<Parent> Parents { get; set; }
    public virtual DbSet<AuditLog> AuditLogs { get; set; }
    public virtual DbSet<Book> Books { get; set; }
    public virtual DbSet<LibraryRecord> LibraryRecords { get; set; }
    public virtual DbSet<Payment> Payments { get; set; }
    public virtual DbSet<HomeworkSubmission> HomeworkSubmissions { get; set; }
    public virtual DbSet<AccessLog> AccessLogs { get; set; }
    public virtual DbSet<Equipment> Equipments { get; set; }
    public virtual DbSet<MedicalRecord> MedicalRecords { get; set; }
    public virtual DbSet<SchoolEvent> SchoolEvents { get; set; }
    public virtual DbSet<CanteenDish> CanteenDishes { get; set; }
    public virtual DbSet<SystemAudit> SystemAudits { get; set; }

    public virtual DbSet<Bus> Buses { get; set; }
    public virtual DbSet<BusRoute> BusRoutes { get; set; }
    public virtual DbSet<StudentBusAssignment> StudentBusAssignments { get; set; }
    public virtual DbSet<Dormitory> Dormitories { get; set; }
    public virtual DbSet<DormRoom> DormRooms { get; set; }
    public virtual DbSet<StudentDormAssignment> StudentDormAssignments { get; set; }
    public virtual DbSet<Olympiad> Olympiads { get; set; }
    public virtual DbSet<StudentOlympiadResult> StudentOlympiadResults { get; set; }
    public virtual DbSet<BehaviorRecord> BehaviorRecords { get; set; }
    public virtual DbSet<Topic> Topics { get; set; }
    public virtual DbSet<LessonPlan> LessonPlans { get; set; }
    public virtual DbSet<Staff> Staffs { get; set; }
    public virtual DbSet<StaffAttendance> StaffAttendances { get; set; }
    public virtual DbSet<Payroll> Payrolls { get; set; }
    public virtual DbSet<Announcement> Announcements { get; set; }
    public virtual DbSet<StudentDocument> StudentDocuments { get; set; }
    public virtual DbSet<Survey> Surveys { get; set; }
    public virtual DbSet<SurveyQuestion> SurveyQuestions { get; set; }
    public virtual DbSet<SurveyResponse> SurveyResponses { get; set; }
    public virtual DbSet<CanteenOrder> CanteenOrders { get; set; }
    public virtual DbSet<CanteenOrderItem> CanteenOrderItems { get; set; }
    public virtual DbSet<Cabinet> Cabinets { get; set; }

    public virtual DbSet<Budget> Budgets { get; set; }
    public virtual DbSet<Expense> Expenses { get; set; }
    public virtual DbSet<Vendor> Vendors { get; set; }
    public virtual DbSet<Invoice> Invoices { get; set; }
    public virtual DbSet<Warehouse> Warehouses { get; set; }
    public virtual DbSet<StockMovement> StockMovements { get; set; }
    public virtual DbSet<MaintenanceRequest> MaintenanceRequests { get; set; }
    public virtual DbSet<MaintenanceLog> MaintenanceLogs { get; set; }
    public virtual DbSet<University> Universities { get; set; }
    public virtual DbSet<Alumni> Alumnis { get; set; }
    public virtual DbSet<StudentApplication> StudentApplications { get; set; }
    public virtual DbSet<CareerCounseling> CareerCounselings { get; set; }
    public virtual DbSet<OnlineCourse> OnlineCourses { get; set; }
    public virtual DbSet<CourseModule> CourseModules { get; set; }
    public virtual DbSet<CourseMaterial> CourseMaterials { get; set; }
    public virtual DbSet<VideoLesson> VideoLessons { get; set; }
    public virtual DbSet<StudentCourseEnrollment> StudentCourseEnrollments { get; set; }
    public virtual DbSet<Incident> Incidents { get; set; }
    public virtual DbSet<Medicine> Medicines { get; set; }
    public virtual DbSet<MedicineDispensation> MedicineDispensations { get; set; }
    public virtual DbSet<PsychologistVisit> PsychologistVisits { get; set; }
    public static string ConnectionString = "Server=.\\SQLEXPRESS;Database=SchoolDB_v2;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True";

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            string[] servers = { ".\\SQLEXPRESS", ".\\SQLEXPRESS01", ".", "(localdb)\\mssqllocaldb" };
            bool connected = false;

            // Try SQL Server instances first
            foreach (var server in servers)
            {
                try
                {
                    var connectionString = $"Server={server};Database=SchoolDB_v2;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True;Connect Timeout=2";
                    var testConnectionString = $"Server={server};Database=master;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True;Connect Timeout=2";
                    
                    // We need a separate builder to test connection
                    var tempBuilder = new DbContextOptionsBuilder<SchoolDbContext>();
                    tempBuilder.UseSqlServer(testConnectionString);
                    
                    using (var context = new Microsoft.EntityFrameworkCore.DbContext(tempBuilder.Options))
                    {
                        if (context.Database.CanConnect())
                        {
                            optionsBuilder.UseSqlServer(connectionString);
                            ConnectionString = connectionString;
                            connected = true;
                            break;
                        }
                    }
                }
                catch { /* Try next */ }
            }

            if (!connected)
            {
                // FALLBACK TO SQLITE if no SQL Server found
                // Use a local file School.db in the app directory
                optionsBuilder.UseSqlite("Data Source=School.db");
            }
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AccessLog>().HasKey(x => x.LogId);
        modelBuilder.Entity<AuditLog>().HasKey(x => x.LogId);
        modelBuilder.Entity<BusRoute>().HasKey(x => x.RouteId);
        modelBuilder.Entity<CanteenDish>().HasKey(x => x.DishId);
        modelBuilder.Entity<CanteenOrder>().HasKey(x => x.OrderId);
        modelBuilder.Entity<CanteenOrderItem>().HasKey(x => x.OrderItemId);
        modelBuilder.Entity<CareerCounseling>().HasKey(x => x.SessionId);
        modelBuilder.Entity<ChatMessage>().HasKey(x => x.MessageId);
        modelBuilder.Entity<CourseMaterial>().HasKey(x => x.MaterialId);
        modelBuilder.Entity<CourseModule>().HasKey(x => x.ModuleId);
        modelBuilder.Entity<Dormitory>().HasKey(x => x.DormId);
        modelBuilder.Entity<DormRoom>().HasKey(x => x.RoomId);
        modelBuilder.Entity<HomeworkSubmission>().HasKey(x => x.SubmissionId);
        modelBuilder.Entity<LessonPlan>().HasKey(x => x.PlanId);
        modelBuilder.Entity<MaintenanceLog>().HasKey(x => x.LogId);
        modelBuilder.Entity<MaintenanceRequest>().HasKey(x => x.RequestId);
        modelBuilder.Entity<MedicineDispensation>().HasKey(x => x.DispensationId);
        modelBuilder.Entity<OnlineCourse>().HasKey(x => x.CourseId);
        modelBuilder.Entity<PsychologistVisit>().HasKey(x => x.VisitId);
        modelBuilder.Entity<SchoolEvent>().HasKey(x => x.EventId);
        modelBuilder.Entity<StaffAttendance>().HasKey(x => x.AttendanceId);
        modelBuilder.Entity<StockMovement>().HasKey(x => x.MovementId);
        modelBuilder.Entity<StudentApplication>().HasKey(x => x.ApplicationId);
        modelBuilder.Entity<StudentBusAssignment>().HasKey(x => x.AssignmentId);
        modelBuilder.Entity<StudentCourseEnrollment>().HasKey(x => x.EnrollmentId);
        modelBuilder.Entity<StudentDocument>().HasKey(x => x.DocumentId);
        modelBuilder.Entity<StudentDormAssignment>().HasKey(x => x.AssignmentId);
        modelBuilder.Entity<StudentOlympiadResult>().HasKey(x => x.ResultId);
        modelBuilder.Entity<StudentTestResult>().HasKey(x => x.ResultId);
        modelBuilder.Entity<SurveyQuestion>().HasKey(x => x.QuestionId);
        modelBuilder.Entity<SurveyResponse>().HasKey(x => x.ResponseId);
        modelBuilder.Entity<TestOption>().HasKey(x => x.OptionId);
        modelBuilder.Entity<TestQuestion>().HasKey(x => x.QuestionId);
        modelBuilder.Entity<VideoLesson>().HasKey(x => x.VideoId);
        modelBuilder.Entity<BehaviorRecord>().HasKey(x => x.RecordId);
        modelBuilder.Entity<MedicalRecord>().HasKey(x => x.RecordId);
        modelBuilder.Entity<LibraryRecord>().HasKey(x => x.RecordId);

        modelBuilder.Entity<Attendance>(entity =>
        {
            entity.HasKey(e => e.AttendanceId).HasName("PK__Attendan__8B69263C6B1E1FF4");

            entity.ToTable("Attendance");

            entity.Property(e => e.AttendanceId).HasColumnName("AttendanceID");
            entity.Property(e => e.ScheduleId).HasColumnName("ScheduleID");
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.StudentId).HasColumnName("StudentID");

            entity.HasOne(d => d.Schedule).WithMany(p => p.Attendances)
                .HasForeignKey(d => d.ScheduleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Attendance_Schedule");

            entity.HasOne(d => d.Student).WithMany(p => p.Attendances)
                .HasForeignKey(d => d.StudentId)
                .HasConstraintName("FK_Attendance_Students");
        });

        modelBuilder.Entity<Class>(entity =>
        {
            entity.HasKey(e => e.ClassId).HasName("PK__Classes__CB1927A05AC4ECA5");

            entity.HasIndex(e => e.ClassName, "UQ__Classes__F8BF561BD3E20E38").IsUnique();

            entity.Property(e => e.ClassId).HasColumnName("ClassID");
            entity.Property(e => e.ClassName).HasMaxLength(10);
            entity.Property(e => e.ClassTeacherId).HasColumnName("ClassTeacherID");

            entity.HasOne(d => d.ClassTeacher).WithMany(p => p.Classes)
                .HasForeignKey(d => d.ClassTeacherId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Classes_Teachers");
        });

        modelBuilder.Entity<Club>(entity =>
        {
            entity.HasKey(e => e.ClubId).HasName("PK__Clubs__D35058C72F2F1F55");

            entity.Property(e => e.ClubId).HasColumnName("ClubID");
            entity.Property(e => e.ClubName).HasMaxLength(100);
            entity.Property(e => e.TeacherId).HasColumnName("TeacherID");

            entity.HasOne(d => d.Teacher).WithMany(p => p.Clubs)
                .HasForeignKey(d => d.TeacherId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Clubs_Teachers");
        });

        modelBuilder.Entity<Grade>(entity =>
        {
            entity.HasKey(e => e.GradeId).HasName("PK__Grades__54F87A37E413632D");
            entity.ToTable("Grades", tb => tb.HasTrigger("trg_Grades_Audit"));

            entity.Property(e => e.GradeId).HasColumnName("GradeID");
            entity.Property(e => e.GradeType).HasMaxLength(50);
            entity.Property(e => e.StudentId).HasColumnName("StudentID");
            entity.Property(e => e.SubjectId).HasColumnName("SubjectID");
            entity.Property(e => e.TeacherId).HasColumnName("TeacherID");

            entity.HasOne(d => d.Student).WithMany(p => p.Grades)
                .HasForeignKey(d => d.StudentId)
                .HasConstraintName("FK_Grades_Students");

            entity.HasOne(d => d.Subject).WithMany(p => p.Grades)
                .HasForeignKey(d => d.SubjectId)
                .HasConstraintName("FK_Grades_Subjects");

            entity.HasOne(d => d.Teacher).WithMany(p => p.Grades)
                .HasForeignKey(d => d.TeacherId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Grades_Teachers");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PK__Roles__8AFACE3A43C0A9D0");

            entity.HasIndex(e => e.RoleName, "UQ__Roles__8A2B616096FA356A").IsUnique();

            entity.Property(e => e.RoleId).HasColumnName("RoleID");
            entity.Property(e => e.RoleName).HasMaxLength(50);
        });

        modelBuilder.Entity<Schedule>(entity =>
        {
            entity.HasKey(e => e.ScheduleId).HasName("PK__Schedule__9C8A5B6928101A38");

            entity.ToTable("Schedule");

            entity.Property(e => e.ScheduleId).HasColumnName("ScheduleID");
            entity.Property(e => e.ClassId).HasColumnName("ClassID");
            entity.Property(e => e.Room).HasMaxLength(20);
            entity.Property(e => e.SubjectId).HasColumnName("SubjectID");
            entity.Property(e => e.TeacherId).HasColumnName("TeacherID");

            entity.HasOne(d => d.Class).WithMany(p => p.Schedules)
                .HasForeignKey(d => d.ClassId)
                .HasConstraintName("FK_Schedule_Classes");

            entity.HasOne(d => d.Subject).WithMany(p => p.Schedules)
                .HasForeignKey(d => d.SubjectId)
                .HasConstraintName("FK_Schedule_Subjects");

            entity.HasOne(d => d.Teacher).WithMany(p => p.Schedules)
                .HasForeignKey(d => d.TeacherId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Schedule_Teachers");
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.StudentId).HasName("PK__Students__32C52A798ADF088D");

            entity.HasIndex(e => e.UserId, "UQ__Students__1788CCADD6944637").IsUnique();

            entity.Property(e => e.StudentId).HasColumnName("StudentID");
            entity.Property(e => e.ClassId).HasColumnName("ClassID");
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.ParentContact).HasMaxLength(255);
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.Property(e => e.ParentId).HasColumnName("ParentID");

            entity.HasOne(d => d.Class).WithMany(p => p.Students)
                .HasForeignKey(d => d.ClassId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Students_Classes");

            entity.HasOne(d => d.Parent).WithMany(p => p.Students)
                .HasForeignKey(d => d.ParentId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Students_Parents");

            entity.HasOne(d => d.User).WithOne(p => p.Student)
                .HasForeignKey<Student>(d => d.UserId)
                .HasConstraintName("FK_Students_Users");

            entity.HasMany(d => d.Clubs).WithMany(p => p.Students)
                .UsingEntity<Dictionary<string, object>>(
                    "StudentClub",
                    r => r.HasOne<Club>().WithMany()
                        .HasForeignKey("ClubId")
                        .HasConstraintName("FK_SC_Clubs"),
                    l => l.HasOne<Student>().WithMany()
                        .HasForeignKey("StudentId")
                        .HasConstraintName("FK_SC_Students"),
                    j =>
                    {
                        j.HasKey("StudentId", "ClubId").HasName("PK__StudentC__5FF02FF5F0BE81C4");
                        j.ToTable("StudentClubs");
                        j.IndexerProperty<int>("StudentId").HasColumnName("StudentID");
                        j.IndexerProperty<int>("ClubId").HasColumnName("ClubID");
                    });
        });

        modelBuilder.Entity<Subject>(entity =>
        {
            entity.HasKey(e => e.SubjectId).HasName("PK__Subjects__AC1BA3880C9512F3");

            entity.HasIndex(e => e.SubjectName, "UQ__Subjects__4C5A7D5556A49DD4").IsUnique();

            entity.Property(e => e.SubjectId).HasColumnName("SubjectID");
            entity.Property(e => e.SubjectName).HasMaxLength(100);
        });

        modelBuilder.Entity<Teacher>(entity =>
        {
            entity.HasKey(e => e.TeacherId).HasName("PK__Teachers__EDF25944DCEAF76B");

            entity.HasIndex(e => e.UserId, "UQ__Teachers__1788CCAD5D14A50D").IsUnique();

            entity.Property(e => e.TeacherId).HasColumnName("TeacherID");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.User).WithOne(p => p.Teacher)
                .HasForeignKey<Teacher>(d => d.UserId)
                .HasConstraintName("FK_Teachers_Users");

            entity.HasMany(d => d.Subjects).WithMany(p => p.Teachers)
                .UsingEntity<Dictionary<string, object>>(
                    "TeacherSubject",
                    r => r.HasOne<Subject>().WithMany()
                        .HasForeignKey("SubjectId")
                        .HasConstraintName("FK_TS_Subjects"),
                    l => l.HasOne<Teacher>().WithMany()
                        .HasForeignKey("TeacherId")
                        .HasConstraintName("FK_TS_Teachers"),
                    j =>
                    {
                        j.HasKey("TeacherId", "SubjectId").HasName("PK__TeacherS__7733E37C688A6364");
                        j.ToTable("TeacherSubjects");
                        j.IndexerProperty<int>("TeacherId").HasColumnName("TeacherID");
                        j.IndexerProperty<int>("SubjectId").HasColumnName("SubjectID");
                    });
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CCACF05182F2");
            entity.ToTable("Users", tb => tb.HasTrigger("trg_GlobalSecurityAudit"));

            entity.HasIndex(e => e.Username, "UQ__Users__536C85E4CE28497B").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.PasswordHash).HasMaxLength(256);
            entity.Property(e => e.RoleId).HasColumnName("RoleID");
            entity.Property(e => e.Username).HasMaxLength(50);
            entity.Property(e => e.LastActivity).HasColumnType("datetime");

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Users_Roles");
        });

        modelBuilder.Entity<ChatMessage>(entity =>
        {
            entity.HasKey(e => e.MessageId);
            entity.ToTable("ChatMessages");
            entity.Property(e => e.MessageId).HasColumnName("MessageID");
            entity.Property(e => e.SenderId).HasColumnName("SenderID");
            entity.Property(e => e.ReceiverId).HasColumnName("ReceiverID");
            entity.Property(e => e.Timestamp).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Sender).WithMany(p => p.SentMessages)
                .HasForeignKey(d => d.SenderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Chat_Sender");

            entity.HasOne(d => d.Receiver).WithMany(p => p.ReceivedMessages)
                .HasForeignKey(d => d.ReceiverId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Chat_Receiver");
        });

        modelBuilder.Entity<Test>(entity =>
        {
            entity.HasKey(e => e.TestId);
            entity.ToTable("Tests");
            entity.Property(e => e.TestId).HasColumnName("TestID");
            entity.Property(e => e.SubjectId).HasColumnName("SubjectID");
            entity.Property(e => e.TeacherId).HasColumnName("TeacherID");
            entity.Property(e => e.Title).HasMaxLength(200);

            entity.HasOne(d => d.Subject).WithMany(p => p.Tests)
                .HasForeignKey(d => d.SubjectId)
                .HasConstraintName("FK_Tests_Subjects");

            entity.HasOne(d => d.Teacher).WithMany(p => p.Tests)
                .HasForeignKey(d => d.TeacherId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tests_Teachers");
        });

        modelBuilder.Entity<TestQuestion>(entity =>
        {
            entity.HasKey(e => e.QuestionId);
            entity.ToTable("TestQuestions");
            entity.Property(e => e.QuestionId).HasColumnName("QuestionID");
            entity.Property(e => e.TestId).HasColumnName("TestID");

            entity.HasOne(d => d.Test).WithMany(p => p.TestQuestions)
                .HasForeignKey(d => d.TestId)
                .HasConstraintName("FK_Questions_Tests");
        });

        modelBuilder.Entity<TestOption>(entity =>
        {
            entity.HasKey(e => e.OptionId);
            entity.ToTable("TestOptions");
            entity.Property(e => e.OptionId).HasColumnName("OptionID");
            entity.Property(e => e.QuestionId).HasColumnName("QuestionID");

            entity.HasOne(d => d.Question).WithMany(p => p.TestOptions)
                .HasForeignKey(d => d.QuestionId)
                .HasConstraintName("FK_Options_Questions");
        });

        modelBuilder.Entity<StudentTestResult>(entity =>
        {
            entity.HasKey(e => e.ResultId);
            entity.ToTable("StudentTestResults");
            entity.Property(e => e.ResultId).HasColumnName("ResultID");
            entity.Property(e => e.StudentId).HasColumnName("StudentID");
            entity.Property(e => e.TestId).HasColumnName("TestID");
            entity.Property(e => e.DateTaken).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Student).WithMany(p => p.StudentTestResults)
                .HasForeignKey(d => d.StudentId)
                .HasConstraintName("FK_Results_Students");

            entity.HasOne(d => d.Test).WithMany(p => p.StudentTestResults)
                .HasForeignKey(d => d.TestId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Results_Tests");
        });

        modelBuilder.Entity<Achievement>(entity =>
        {
            entity.HasKey(e => e.AchievementId);
            entity.ToTable("Achievements");
            entity.Property(e => e.AchievementId).HasColumnName("AchievementID");
            entity.Property(e => e.Title).HasMaxLength(100);
            entity.Property(e => e.IconPath).HasMaxLength(255);

            entity.HasMany(d => d.Students).WithMany(p => p.Achievements)
                .UsingEntity<Dictionary<string, object>>(
                    "StudentAchievement",
                    r => r.HasOne<Student>().WithMany()
                        .HasForeignKey("StudentId")
                        .HasConstraintName("FK_SA_Students"),
                    l => l.HasOne<Achievement>().WithMany()
                        .HasForeignKey("AchievementId")
                        .HasConstraintName("FK_SA_Achievements"),
                    j =>
                    {
                        j.HasKey("StudentId", "AchievementId");
                        j.ToTable("StudentAchievements");
                        j.IndexerProperty<int>("StudentId").HasColumnName("StudentID");
                        j.IndexerProperty<int>("AchievementId").HasColumnName("AchievementID");
                    });
        });

        modelBuilder.Entity<Parent>(entity =>
        {
            entity.HasKey(e => e.ParentId);
            entity.ToTable("Parents");
            entity.Property(e => e.ParentId).HasColumnName("ParentID");
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.TelegramUsername).HasMaxLength(50);
            entity.Property(e => e.TelegramChatId).HasMaxLength(50);
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.User).WithOne(p => p.Parent)
                .HasForeignKey<Parent>(d => d.UserId)
                .HasConstraintName("FK_Parents_Users");
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.LogId);
            entity.ToTable("AuditLogs");
            entity.Property(e => e.LogId).HasColumnName("LogID");
            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.Action).HasMaxLength(100);
            entity.Property(e => e.Timestamp).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.User).WithMany()
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_AuditLogs_Users")
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(e => e.BookId);
            entity.Property(e => e.Title).HasMaxLength(200);
            entity.Property(e => e.Author).HasMaxLength(150);
            entity.Property(e => e.ISBN).HasMaxLength(50);
        });

        modelBuilder.Entity<LibraryRecord>(entity =>
        {
            entity.HasKey(e => e.RecordId);
            entity.HasOne(d => d.Book).WithMany(p => p.LibraryRecords).HasForeignKey(d => d.BookId);
            entity.HasOne(d => d.Student).WithMany().HasForeignKey(d => d.StudentId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.PaymentId);
            entity.Property(e => e.Amount).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.HasOne(d => d.Parent).WithMany().HasForeignKey(d => d.ParentId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<HomeworkSubmission>(entity =>
        {
            entity.HasKey(e => e.SubmissionId);
            entity.HasOne(d => d.Schedule).WithMany(p => p.HomeworkSubmissions).HasForeignKey(d => d.ScheduleId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(d => d.Student).WithMany().HasForeignKey(d => d.StudentId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AccessLog>(entity =>
        {
            entity.HasKey(e => e.LogId);
            entity.Property(e => e.Direction).HasMaxLength(20);
            entity.HasOne(d => d.Student).WithMany().HasForeignKey(d => d.StudentId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Equipment>(entity => { entity.HasKey(e => e.EquipmentId); entity.Property(e => e.Cost).HasColumnType("decimal(18,2)"); });
        modelBuilder.Entity<MedicalRecord>(entity => { entity.HasKey(e => e.RecordId); entity.HasOne(d => d.Student).WithMany().HasForeignKey(d => d.StudentId); });
        modelBuilder.Entity<SchoolEvent>(entity => { entity.HasKey(e => e.EventId); });
        modelBuilder.Entity<CanteenDish>(entity => { entity.HasKey(e => e.DishId); entity.Property(e => e.Price).HasColumnType("decimal(18,2)"); });

        // Global Unicode configuration
        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entity.GetProperties())
            {
                if (property.ClrType == typeof(string))
                {
                    property.SetIsUnicode(true);
                }
            }
        }

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
