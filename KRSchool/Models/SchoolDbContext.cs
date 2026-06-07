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

    public virtual DbSet<Class> Classes { get; set; }
    public virtual DbSet<Grade> Grades { get; set; }
    public virtual DbSet<Schedule> Schedules { get; set; }
    public virtual DbSet<Student> Students { get; set; }
    public virtual DbSet<Subject> Subjects { get; set; }
    public virtual DbSet<Teacher> Teachers { get; set; }
    public virtual DbSet<User> Users { get; set; }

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
        modelBuilder.Entity<Class>(entity =>
        {
            entity.HasKey(e => e.ClassId);
            entity.Property(e => e.ClassName).HasMaxLength(10);
            entity.HasOne(d => d.ClassTeacher).WithMany(p => p.Classes)
                .HasForeignKey(d => d.ClassTeacherId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Grade>(entity =>
        {
            entity.HasKey(e => e.GradeId);
            entity.Property(e => e.GradeType).HasMaxLength(50);
            entity.HasOne(d => d.Student).WithMany(p => p.Grades)
                .HasForeignKey(d => d.StudentId);
            entity.HasOne(d => d.Subject).WithMany(p => p.Grades)
                .HasForeignKey(d => d.SubjectId);
            entity.HasOne(d => d.Teacher).WithMany(p => p.Grades)
                .HasForeignKey(d => d.TeacherId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<Schedule>(entity =>
        {
            entity.HasKey(e => e.ScheduleId);
            entity.Property(e => e.Room).HasMaxLength(20);
            entity.HasOne(d => d.Class).WithMany(p => p.Schedules)
                .HasForeignKey(d => d.ClassId);
            entity.HasOne(d => d.Subject).WithMany(p => p.Schedules)
                .HasForeignKey(d => d.SubjectId);
            entity.HasOne(d => d.Teacher).WithMany(p => p.Schedules)
                .HasForeignKey(d => d.TeacherId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.StudentId);
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.ParentName).HasMaxLength(100);
            entity.Property(e => e.ParentPhone).HasMaxLength(20);
            entity.Property(e => e.ParentTelegram).HasMaxLength(50);
            entity.Property(e => e.ParentTelegramChatId).HasMaxLength(50);
            entity.HasOne(d => d.Class).WithMany(p => p.Students)
                .HasForeignKey(d => d.ClassId)
                .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(d => d.User).WithOne(p => p.Student)
                .HasForeignKey<Student>(d => d.UserId);
        });

        modelBuilder.Entity<Subject>(entity =>
        {
            entity.HasKey(e => e.SubjectId);
            entity.Property(e => e.SubjectName).HasMaxLength(100);
        });

        modelBuilder.Entity<Teacher>(entity =>
        {
            entity.HasKey(e => e.TeacherId);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.HasOne(d => d.User).WithOne(p => p.Teacher)
                .HasForeignKey<Teacher>(d => d.UserId);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.PasswordHash).HasMaxLength(256);
            entity.Property(e => e.Username).HasMaxLength(50);
            entity.Property(e => e.RoleName).HasMaxLength(50);
            entity.Property(e => e.LastActivity).HasColumnType("datetime");
            entity.Property(e => e.AvatarPath).HasMaxLength(255);
            entity.Property(e => e.ThemePreference).HasMaxLength(20);
        });
    }
}
