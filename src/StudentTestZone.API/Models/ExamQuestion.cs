namespace StudentTestZone.API.Models;

public class ExamQuestion
{
    public int Id { get; set; }
    public int ExamId { get; set; }
    public int QuestionId { get; set; }
    public int OrderNumber { get; set; }
    
    // Navigation properties
    public Exam Exam { get; set; } = null!;
    public Question Question { get; set; } = null!;
}
