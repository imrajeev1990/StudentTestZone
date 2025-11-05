namespace StudentTestZone.API.Models;

public class ExamResult
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int ExamId { get; set; }
    public int Score { get; set; }
    public int TotalQuestions { get; set; }
    public int CorrectAnswers { get; set; }
    public DateTime CompletedAt { get; set; } = DateTime.UtcNow;
    public bool Passed { get; set; }
    
    // Navigation properties
    public User User { get; set; } = null!;
    public Exam Exam { get; set; } = null!;
    public ICollection<UserAnswer> UserAnswers { get; set; } = new List<UserAnswer>();
}
