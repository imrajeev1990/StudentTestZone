using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentTestZone.API.Data;
using StudentTestZone.API.DTOs;
using StudentTestZone.API.Models;

namespace StudentTestZone.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExamsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ExamsController> _logger;

    public ExamsController(ApplicationDbContext context, ILogger<ExamsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ExamDto>>> GetExams()
    {
        var exams = await _context.Exams
            .Where(e => e.IsActive)
            .Include(e => e.ExamQuestions)
            .Select(e => new ExamDto
            {
                Id = e.Id,
                Title = e.Title,
                Description = e.Description,
                DurationMinutes = e.DurationMinutes,
                PassingScore = e.PassingScore,
                QuestionCount = e.ExamQuestions.Count,
                IsActive = e.IsActive
            })
            .ToListAsync();

        return Ok(exams);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ExamDetailDto>> GetExam(int id)
    {
        var exam = await _context.Exams
            .Include(e => e.ExamQuestions)
            .ThenInclude(eq => eq.Question)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (exam == null)
        {
            return NotFound(new { message = "Exam not found" });
        }

        var examDetail = new ExamDetailDto
        {
            Id = exam.Id,
            Title = exam.Title,
            Description = exam.Description,
            DurationMinutes = exam.DurationMinutes,
            PassingScore = exam.PassingScore,
            QuestionCount = exam.ExamQuestions.Count,
            IsActive = exam.IsActive,
            Questions = exam.ExamQuestions
                .OrderBy(eq => eq.OrderNumber)
                .Select(eq => new QuestionDto
                {
                    Id = eq.Question.Id,
                    Text = eq.Question.Text,
                    OptionA = eq.Question.OptionA,
                    OptionB = eq.Question.OptionB,
                    OptionC = eq.Question.OptionC,
                    OptionD = eq.Question.OptionD,
                    Category = eq.Question.Category,
                    DifficultyLevel = eq.Question.DifficultyLevel
                })
                .ToList()
        };

        return Ok(examDetail);
    }

    [HttpPost("submit")]
    public async Task<ActionResult<ExamResultDto>> SubmitExam(SubmitExamDto submitExam)
    {
        var exam = await _context.Exams
            .Include(e => e.ExamQuestions)
            .ThenInclude(eq => eq.Question)
            .FirstOrDefaultAsync(e => e.Id == submitExam.ExamId);

        if (exam == null)
        {
            return NotFound(new { message = "Exam not found" });
        }

        var user = await _context.Users.FindAsync(submitExam.UserId);
        if (user == null)
        {
            return NotFound(new { message = "User not found" });
        }

        var questions = exam.ExamQuestions.Select(eq => eq.Question).ToList();
        var correctAnswers = 0;
        var userAnswers = new List<UserAnswer>();

        foreach (var answer in submitExam.Answers)
        {
            var question = questions.FirstOrDefault(q => q.Id == answer.QuestionId);
            if (question != null)
            {
                var isCorrect = question.CorrectAnswer.Equals(answer.SelectedAnswer, StringComparison.OrdinalIgnoreCase);
                if (isCorrect)
                {
                    correctAnswers++;
                }

                userAnswers.Add(new UserAnswer
                {
                    QuestionId = answer.QuestionId,
                    SelectedAnswer = answer.SelectedAnswer,
                    IsCorrect = isCorrect
                });
            }
        }

        var totalQuestions = questions.Count;
        var score = totalQuestions > 0 ? (int)((double)correctAnswers / totalQuestions * 100) : 0;
        var passed = score >= exam.PassingScore;

        var examResult = new ExamResult
        {
            UserId = submitExam.UserId,
            ExamId = submitExam.ExamId,
            Score = score,
            TotalQuestions = totalQuestions,
            CorrectAnswers = correctAnswers,
            Passed = passed,
            CompletedAt = DateTime.UtcNow,
            UserAnswers = userAnswers
        };

        _context.ExamResults.Add(examResult);
        await _context.SaveChangesAsync();

        var resultDto = new ExamResultDto
        {
            Id = examResult.Id,
            ExamTitle = exam.Title,
            Username = user.Username,
            Score = score,
            TotalQuestions = totalQuestions,
            CorrectAnswers = correctAnswers,
            Passed = passed,
            CompletedAt = examResult.CompletedAt
        };

        return Ok(resultDto);
    }

    [HttpGet("results/{userId}")]
    public async Task<ActionResult<IEnumerable<ExamResultDto>>> GetUserResults(int userId)
    {
        var results = await _context.ExamResults
            .Include(er => er.Exam)
            .Include(er => er.User)
            .Where(er => er.UserId == userId)
            .OrderByDescending(er => er.CompletedAt)
            .Select(er => new ExamResultDto
            {
                Id = er.Id,
                ExamTitle = er.Exam.Title,
                Username = er.User.Username,
                Score = er.Score,
                TotalQuestions = er.TotalQuestions,
                CorrectAnswers = er.CorrectAnswers,
                Passed = er.Passed,
                CompletedAt = er.CompletedAt
            })
            .ToListAsync();

        return Ok(results);
    }
}
