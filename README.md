# StudentTestZone

A comprehensive platform for KYP (Know Your Progress) learners and MCQ (Multiple Choice Question) exam conducting system.

## Features

- 📝 **MCQ Exam Management**: Create and manage multiple choice question exams
- 👥 **User Management**: Support for Students, Teachers, and Admins
- ⏱️ **Timed Exams**: Configurable exam duration with countdown timer
- 📊 **Real-time Results**: Instant scoring and detailed feedback
- 🎯 **Question Bank**: Organize questions by category and difficulty level
- 📈 **Progress Tracking**: Track student performance and exam history
- 🌐 **Web-based Interface**: Responsive HTML5 frontend with modern UI
- 💾 **In-Memory Database**: Quick setup with Entity Framework Core

## Technology Stack

- **Backend**: ASP.NET Core 9.0 Web API
- **Database**: Entity Framework Core with In-Memory Database
- **Frontend**: HTML5, CSS3, JavaScript (Vanilla)
- **Architecture**: RESTful API with MVC pattern

## Project Structure

```
StudentTestZone/
├── src/
│   └── StudentTestZone.API/
│       ├── Controllers/          # API Controllers
│       │   ├── ExamsController.cs
│       │   ├── UsersController.cs
│       │   └── QuestionsController.cs
│       ├── Models/               # Domain Models
│       │   ├── User.cs
│       │   ├── Question.cs
│       │   ├── Exam.cs
│       │   ├── ExamQuestion.cs
│       │   ├── ExamResult.cs
│       │   └── UserAnswer.cs
│       ├── Data/                 # Database Context
│       │   └── ApplicationDbContext.cs
│       ├── DTOs/                 # Data Transfer Objects
│       │   └── ExamDto.cs
│       ├── wwwroot/              # Static Files
│       │   └── index.html        # Frontend UI
│       └── Program.cs            # Application Entry Point
├── StudentTestZone.sln
└── README.md
```

## Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) or later

## Getting Started

### 1. Clone the Repository

```bash
git clone https://github.com/imrajeev1990/StudentTestZone.git
cd StudentTestZone
```

### 2. Build the Project

```bash
dotnet build
```

### 3. Run the Application

```bash
cd src/StudentTestZone.API
dotnet run
```

The application will start at:
- HTTPS: `https://localhost:7252`
- HTTP: `http://localhost:5130`

### 4. Access the Application

Open your web browser and navigate to:
- **Web Interface**: `https://localhost:7252` or `http://localhost:5130`
- **API Documentation**: `https://localhost:7252/openapi/v1.json` (in development mode)

## API Endpoints

### Exams

- `GET /api/exams` - Get all active exams
- `GET /api/exams/{id}` - Get exam details with questions
- `POST /api/exams/submit` - Submit exam answers
- `GET /api/exams/results/{userId}` - Get user's exam results

### Users

- `GET /api/users` - Get all users
- `GET /api/users/{id}` - Get user by ID
- `POST /api/users` - Create new user

### Questions

- `GET /api/questions` - Get all questions (optional: filter by category)
- `GET /api/questions/{id}` - Get question by ID
- `POST /api/questions` - Create new question
- `GET /api/questions/categories` - Get all question categories

## Sample Data

The application comes pre-loaded with sample data:

### Users
- **Admin** (ID: 1) - admin@studenttestzone.com
- **Teacher 1** (ID: 2) - teacher1@studenttestzone.com
- **Student 1** (ID: 3) - student1@studenttestzone.com

### Exam
- **General Knowledge Test** - 5 questions covering various topics
  - Duration: 30 minutes
  - Passing Score: 60%

### Question Categories
- General Knowledge
- Mathematics
- Literature
- Science

## Usage

1. **Select a User**: Choose from Admin, Teacher, or Student
2. **Browse Exams**: View available exams with details
3. **Take an Exam**: Click on an exam to start
4. **Answer Questions**: Select answers for each multiple-choice question
5. **Submit**: Click "Submit Exam" when done
6. **View Results**: See your score, pass/fail status, and detailed breakdown

## Features in Detail

### Exam Taking
- Clean, intuitive interface for taking exams
- Visual feedback when selecting answers
- Timer countdown showing remaining time
- Auto-submit when time expires
- Cancel option to return to exam list

### Results
- Immediate scoring
- Pass/fail indication based on passing score
- Detailed breakdown of performance
- Number of correct answers
- Completion timestamp

## Development

### Adding New Questions

Use the POST endpoint to add questions:

```bash
POST /api/questions
Content-Type: application/json

{
  "text": "Your question text?",
  "optionA": "Option A",
  "optionB": "Option B",
  "optionC": "Option C",
  "optionD": "Option D",
  "correctAnswer": "A",
  "category": "Your Category",
  "difficultyLevel": "Easy"
}
```

### Database

The application uses an in-memory database that resets on restart. To use a persistent database:

1. Install SQL Server or PostgreSQL provider
2. Update `Program.cs` to use the appropriate provider
3. Run migrations to create the database schema

## Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## License

This project is licensed under the MIT License - see the LICENSE file for details.

## Support

For issues, questions, or contributions, please visit the [GitHub repository](https://github.com/imrajeev1990/StudentTestZone).
