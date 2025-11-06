

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ModernQuizApp
{
    

    public class Category
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public virtual ICollection<Question> Questions { get; set; } = new List<Question>();
        public virtual ICollection<QuizSession> QuizSessions { get; set; } = new List<QuizSession>();
    }

    public class Question
    {
        public int Id { get; set; }

        public int CategoryId { get; set; }

        [Required]
        public string QuestionText { get; set; }

        [Required]
        public string OptionA { get; set; }

        [Required]
        public string OptionB { get; set; }

        [Required]
        public string OptionC { get; set; }

        [Required]
        public string OptionD { get; set; }

        [Required]
        public string CorrectAnswer { get; set; }

        [MaxLength(1000)]
        public string? Explanation { get; set; }

        public DifficultyLevel Difficulty { get; set; } = DifficultyLevel.Medium;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public virtual Category Category { get; set; }
    }

    public class Player
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string FirstName { get; set; }

        [Required, MaxLength(100)]
        public string LastName { get; set; }

        [MaxLength(150)]
        public string? Email { get; set; }  

        public DateTime RegisteredAt { get; set; } = DateTime.Now;

        public virtual ICollection<QuizSession> QuizSessions { get; set; } = new List<QuizSession>();

        public string FullName => $"{FirstName} {LastName}";
    }

    public class QuizSession
    {
        public int Id { get; set; }

        public int PlayerId { get; set; }

        public int CategoryId { get; set; }

        public int TotalQuestions { get; set; }

        public int CorrectAnswers { get; set; }

        public int Score { get; set; }

        public TimeSpan Duration { get; set; }

        public DateTime StartedAt { get; set; }

        public DateTime? CompletedAt { get; set; }

        public bool IsCompleted { get; set; }

        public virtual Player Player { get; set; }
        public virtual Category Category { get; set; }
        public virtual ICollection<Answer> Answers { get; set; } = new List<Answer>();

        public double AccuracyPercentage => TotalQuestions > 0 ? (CorrectAnswers * 100.0 / TotalQuestions) : 0;
    }

    public class Answer
    {
        public int Id { get; set; }

        public int QuizSessionId { get; set; }

        public int QuestionId { get; set; }

        public string SelectedAnswer { get; set; }

        public bool IsCorrect { get; set; }

        public DateTime AnsweredAt { get; set; } = DateTime.Now;

        public virtual QuizSession QuizSession { get; set; }
    }

    public enum DifficultyLevel
    {
        Easy = 1,
        Medium = 2,
        Hard = 3
    }

    public class QuizQuestion
    {
        public int QuestionId { get; set; }
        public string QuestionText { get; set; }
        public string OptionA { get; set; }
        public string OptionB { get; set; }
        public string OptionC { get; set; }
        public string OptionD { get; set; }
        public string CorrectAnswer { get; set; }
        public int QuestionNumber { get; set; }
        public int TotalQuestions { get; set; }
    }

    public class QuizResult
    {
        public string PlayerName { get; set; }
        public string CategoryName { get; set; }
        public int TotalQuestions { get; set; }
        public int CorrectAnswers { get; set; }
        public int Score { get; set; }
        public double AccuracyPercentage { get; set; }
        public TimeSpan Duration { get; set; }
        public DateTime CompletedAt { get; set; }
    }

    public class PlayerStatistics
    {
        public string PlayerName { get; set; }
        public int TotalGamesPlayed { get; set; }
        public int TotalScore { get; set; }
        public double AverageScore { get; set; }
        public double AverageAccuracy { get; set; }
        public int HighestScore { get; set; }
        public string FavoriteCategory { get; set; }
    }

    public class CategoryStatistics
    {
        public string CategoryName { get; set; }
        public int TotalQuestions { get; set; }
        public int TimesPlayed { get; set; }
        public double AverageScore { get; set; }
        public int HighestScore { get; set; }
    }
}