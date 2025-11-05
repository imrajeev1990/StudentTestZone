using Microsoft.EntityFrameworkCore;
using StudentTestZone.API.Models;

namespace StudentTestZone.API.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Question> Questions { get; set; }
    public DbSet<Exam> Exams { get; set; }
    public DbSet<ExamQuestion> ExamQuestions { get; set; }
    public DbSet<ExamResult> ExamResults { get; set; }
    public DbSet<UserAnswer> UserAnswers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure relationships
        modelBuilder.Entity<ExamQuestion>()
            .HasOne(eq => eq.Exam)
            .WithMany(e => e.ExamQuestions)
            .HasForeignKey(eq => eq.ExamId);

        modelBuilder.Entity<ExamQuestion>()
            .HasOne(eq => eq.Question)
            .WithMany(q => q.ExamQuestions)
            .HasForeignKey(eq => eq.QuestionId);

        modelBuilder.Entity<ExamResult>()
            .HasOne(er => er.User)
            .WithMany(u => u.ExamResults)
            .HasForeignKey(er => er.UserId);

        modelBuilder.Entity<ExamResult>()
            .HasOne(er => er.Exam)
            .WithMany(e => e.ExamResults)
            .HasForeignKey(er => er.ExamId);

        modelBuilder.Entity<UserAnswer>()
            .HasOne(ua => ua.ExamResult)
            .WithMany(er => er.UserAnswers)
            .HasForeignKey(ua => ua.ExamResultId);

        modelBuilder.Entity<UserAnswer>()
            .HasOne(ua => ua.Question)
            .WithMany()
            .HasForeignKey(ua => ua.QuestionId);

        // Seed initial data
        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        // Seed Users
        modelBuilder.Entity<User>().HasData(
            new User { Id = 1, Username = "admin", Email = "admin@studenttestzone.com", Role = "Admin", CreatedAt = DateTime.UtcNow },
            new User { Id = 2, Username = "teacher1", Email = "teacher1@studenttestzone.com", Role = "Teacher", CreatedAt = DateTime.UtcNow },
            new User { Id = 3, Username = "student1", Email = "student1@studenttestzone.com", Role = "Student", CreatedAt = DateTime.UtcNow }
        );

        // Seed Questions
        modelBuilder.Entity<Question>().HasData(
            new Question
            {
                Id = 1,
                Text = "What is the capital of India?",
                OptionA = "Mumbai",
                OptionB = "New Delhi",
                OptionC = "Kolkata",
                OptionD = "Chennai",
                CorrectAnswer = "B",
                Category = "General Knowledge",
                DifficultyLevel = "Easy",
                CreatedAt = DateTime.UtcNow
            },
            new Question
            {
                Id = 2,
                Text = "What is 2 + 2?",
                OptionA = "3",
                OptionB = "4",
                OptionC = "5",
                OptionD = "6",
                CorrectAnswer = "B",
                Category = "Mathematics",
                DifficultyLevel = "Easy",
                CreatedAt = DateTime.UtcNow
            },
            new Question
            {
                Id = 3,
                Text = "Who wrote 'Romeo and Juliet'?",
                OptionA = "Charles Dickens",
                OptionB = "William Shakespeare",
                OptionC = "Jane Austen",
                OptionD = "Mark Twain",
                CorrectAnswer = "B",
                Category = "Literature",
                DifficultyLevel = "Medium",
                CreatedAt = DateTime.UtcNow
            },
            new Question
            {
                Id = 4,
                Text = "What is the largest planet in our solar system?",
                OptionA = "Earth",
                OptionB = "Mars",
                OptionC = "Jupiter",
                OptionD = "Saturn",
                CorrectAnswer = "C",
                Category = "Science",
                DifficultyLevel = "Easy",
                CreatedAt = DateTime.UtcNow
            },
            new Question
            {
                Id = 5,
                Text = "What is the chemical symbol for water?",
                OptionA = "H2O",
                OptionB = "CO2",
                OptionC = "O2",
                OptionD = "NaCl",
                CorrectAnswer = "A",
                Category = "Science",
                DifficultyLevel = "Easy",
                CreatedAt = DateTime.UtcNow
            }
        );

        // Seed Exam
        modelBuilder.Entity<Exam>().HasData(
            new Exam
            {
                Id = 1,
                Title = "General Knowledge Test",
                Description = "A comprehensive test covering various topics for KYP learners",
                DurationMinutes = 30,
                PassingScore = 60,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            }
        );

        // Seed ExamQuestions
        modelBuilder.Entity<ExamQuestion>().HasData(
            new ExamQuestion { Id = 1, ExamId = 1, QuestionId = 1, OrderNumber = 1 },
            new ExamQuestion { Id = 2, ExamId = 1, QuestionId = 2, OrderNumber = 2 },
            new ExamQuestion { Id = 3, ExamId = 1, QuestionId = 3, OrderNumber = 3 },
            new ExamQuestion { Id = 4, ExamId = 1, QuestionId = 4, OrderNumber = 4 },
            new ExamQuestion { Id = 5, ExamId = 1, QuestionId = 5, OrderNumber = 5 }
        );
    }
}
