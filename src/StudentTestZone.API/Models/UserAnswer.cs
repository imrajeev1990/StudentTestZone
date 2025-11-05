namespace StudentTestZone.API.Models;

public class UserAnswer
{
    public int Id { get; set; }
    public int ExamResultId { get; set; }
    public int QuestionId { get; set; }
    public string SelectedAnswer { get; set; } = string.Empty; // A, B, C, or D
    public bool IsCorrect { get; set; }
    
    // Navigation properties
    public ExamResult ExamResult { get; set; } = null!;
    public Question Question { get; set; } = null!;
}
