using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ModernQuizApp
{
  
    public interface IQuizService
    {
        Task<List<Category>> GetAllCategoriesAsync();
        Task<int> StartQuizAsync(int playerId, int categoryId);
        Task<QuizQuestion> GetNextQuestionAsync(int sessionId);
        Task<bool> SubmitAnswerAsync(int sessionId, int questionId, string answer);
        Task<QuizResult> CompleteQuizAsync(int sessionId);
    }

    public interface IPlayerService
    {
        Task<Player> CreatePlayerAsync(string firstName, string lastName, string email = null);
        Task<Player> GetPlayerByIdAsync(int playerId);
        Task<List<Player>> GetAllPlayersAsync();
        Task<PlayerStatistics> GetPlayerStatisticsAsync(int playerId);
    }

    public interface IStatisticsService
    {
        Task<List<QuizResult>> GetTopScoresAsync(int count = 10);
        Task<List<QuizResult>> GetRecentGamesAsync(int count = 20);
        Task<List<CategoryStatistics>> GetCategoryStatisticsAsync();
        Task<List<PlayerStatistics>> GetLeaderboardAsync(int count = 10);
        Task<int> GetTotalGamesPlayedAsync();
        Task<List<Player>> GetPlayersWithoutGamesAsync();
    }


    public class QuizService : IQuizService
    {
        private readonly QuizDbContext _context;
        private readonly Dictionary<int, List<QuizQuestion>> _sessionQuestions = new();
        private readonly Dictionary<int, int> _currentQuestionIndex = new();

        public QuizService(QuizDbContext context)
        {
            _context = context;
        }

        public async Task<List<Category>> GetAllCategoriesAsync()
        {
            return await _context.Categories
                .Include(c => c.Questions)
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<int> StartQuizAsync(int playerId, int categoryId)
        {
            try
            {
              
                var playerExists = await _context.Players.AnyAsync(p => p.Id == playerId);
                if (!playerExists)
                {
                    throw new InvalidOperationException($"Player with ID {playerId} does not exist in the database.");
                }

              
                var categoryExists = await _context.Categories.AnyAsync(c => c.Id == categoryId);
                if (!categoryExists)
                {
                    throw new InvalidOperationException($"Category with ID {categoryId} does not exist in the database.");
                }

                var allQuestions = await _context.Questions
                    .Where(q => q.CategoryId == categoryId)
                    .Select(q => new QuizQuestion
                    {
                        QuestionId = q.Id,
                        QuestionText = q.QuestionText,
                        OptionA = q.OptionA,
                        OptionB = q.OptionB,
                        OptionC = q.OptionC,
                        OptionD = q.OptionD,
                        CorrectAnswer = q.CorrectAnswer,
                        TotalQuestions = 10
                    })
                    .ToListAsync();

                if (allQuestions.Count < 10)
                {
                    throw new InvalidOperationException($"Category must have at least 10 questions. Found: {allQuestions.Count}");
                }

              
                var random = new Random();
                var questions = allQuestions
                    .OrderBy(x => random.Next())
                    .Take(10)
                    .ToList();

         
                for (int i = 0; i < questions.Count; i++)
                {
                    questions[i].QuestionNumber = i + 1;
                }

                
                var session = new QuizSession
                {
                    PlayerId = playerId,
                    CategoryId = categoryId,
                    TotalQuestions = 10,
                    CorrectAnswers = 0,
                    Score = 0,
                    StartedAt = DateTime.Now,
                    IsCompleted = false
                };

                _context.QuizSessions.Add(session);

                
                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateException dbEx)
                {
                    var innerException = dbEx.InnerException?.Message ?? "No inner exception";
                    throw new InvalidOperationException(
                        $"Database error while creating quiz session:\n" +
                        $"Player ID: {playerId}\n" +
                        $"Category ID: {categoryId}\n" +
                        $"Error: {dbEx.Message}\n" +
                        $"Inner Exception: {innerException}",
                        dbEx);
                }

                _sessionQuestions[session.Id] = questions;
                _currentQuestionIndex[session.Id] = 0;

                return session.Id;
            }
            catch (Exception ex)
            {
               
                throw new InvalidOperationException(
                    $"Failed to start quiz. Player ID: {playerId}, Category ID: {categoryId}. Error: {ex.Message}",
                    ex);
            }
        }

        public async Task<QuizQuestion> GetNextQuestionAsync(int sessionId)
        {
            if (!_sessionQuestions.ContainsKey(sessionId))
            {
                return null;
            }

            var index = _currentQuestionIndex[sessionId];
            var questions = _sessionQuestions[sessionId];

            if (index >= questions.Count)
            {
                return null;
            }

            return await Task.FromResult(questions[index]);
        }

        public async Task<bool> SubmitAnswerAsync(int sessionId, int questionId, string answer)
        {
            var question = await _context.Questions.FindAsync(questionId);
            var session = await _context.QuizSessions.FindAsync(sessionId);

            if (question == null || session == null)
            {
                return false;
            }

            bool isCorrect = answer == question.CorrectAnswer;

            var answerRecord = new Answer
            {
                QuizSessionId = sessionId,
                QuestionId = questionId,
                SelectedAnswer = answer,
                IsCorrect = isCorrect,
                AnsweredAt = DateTime.Now
            };

            _context.Answers.Add(answerRecord);

            if (isCorrect)
            {
                session.CorrectAnswers++;
                session.Score += 5; 
            }

            await _context.SaveChangesAsync();
            if (_currentQuestionIndex.ContainsKey(sessionId))
            {
                _currentQuestionIndex[sessionId]++;
            }

            return isCorrect;
        }

        public async Task<QuizResult> CompleteQuizAsync(int sessionId)
        {
            var session = await _context.QuizSessions
                .Include(s => s.Player)
                .Include(s => s.Category)
                .FirstOrDefaultAsync(s => s.Id == sessionId);

            if (session == null)
            {
                throw new InvalidOperationException("Quiz session not found");
            }

            session.CompletedAt = DateTime.Now;
            session.Duration = session.CompletedAt.Value - session.StartedAt;
            session.IsCompleted = true;

            await _context.SaveChangesAsync();

            _sessionQuestions.Remove(sessionId);
            _currentQuestionIndex.Remove(sessionId);

            return new QuizResult
            {
                PlayerName = session.Player.FullName,
                CategoryName = session.Category.Name,
                TotalQuestions = session.TotalQuestions,
                CorrectAnswers = session.CorrectAnswers,
                Score = session.Score,
                AccuracyPercentage = session.AccuracyPercentage,
                Duration = session.Duration,
                CompletedAt = session.CompletedAt.Value
            };
        }
    }


    public class PlayerService : IPlayerService
    {
        private readonly QuizDbContext _context;

        public PlayerService(QuizDbContext context)
        {
            _context = context;
        }

        public async Task<Player> CreatePlayerAsync(string firstName, string lastName, string email = null)
        {
            var player = new Player
            {
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                RegisteredAt = DateTime.Now
            };

            _context.Players.Add(player);
            await _context.SaveChangesAsync();

            return player;
        }

        public async Task<Player> GetPlayerByIdAsync(int playerId)
        {
            return await _context.Players.FindAsync(playerId);
        }

        public async Task<List<Player>> GetAllPlayersAsync()
        {
            return await _context.Players
                .OrderBy(p => p.LastName)
                .ThenBy(p => p.FirstName)
                .ToListAsync();
        }

        public async Task<PlayerStatistics> GetPlayerStatisticsAsync(int playerId)
        {
            var player = await _context.Players.FindAsync(playerId);
            if (player == null) return null;

            var sessions = await _context.QuizSessions
                .Include(s => s.Category)
                .Where(s => s.PlayerId == playerId && s.IsCompleted)
                .ToListAsync();

            if (!sessions.Any())
            {
                return new PlayerStatistics
                {
                    PlayerName = player.FullName,
                    TotalGamesPlayed = 0
                };
            }

            var favoriteCategory = sessions
                .GroupBy(s => s.Category.Name)
                .OrderByDescending(g => g.Count())
                .First()
                .Key;

            return new PlayerStatistics
            {
                PlayerName = player.FullName,
                TotalGamesPlayed = sessions.Count,
                TotalScore = sessions.Sum(s => s.Score),
                AverageScore = sessions.Average(s => s.Score),
                AverageAccuracy = sessions.Average(s => s.AccuracyPercentage),
                HighestScore = sessions.Max(s => s.Score),
                FavoriteCategory = favoriteCategory
            };
        }
    }

    
    public class StatisticsService : IStatisticsService
    {
        private readonly QuizDbContext _context;

        public StatisticsService(QuizDbContext context)
        {
            _context = context;
        }

        public async Task<List<QuizResult>> GetTopScoresAsync(int count = 10)
        {
            return await _context.QuizSessions
                .Include(s => s.Player)
                .Include(s => s.Category)
                .Where(s => s.IsCompleted)
                .OrderByDescending(s => s.Score)
                .ThenByDescending(s => s.CorrectAnswers)
                .Take(count)
                .Select(s => new QuizResult
                {
                    PlayerName = s.Player.FullName,
                    CategoryName = s.Category.Name,
                    TotalQuestions = s.TotalQuestions,
                    CorrectAnswers = s.CorrectAnswers,
                    Score = s.Score,
                    AccuracyPercentage = s.AccuracyPercentage,
                    Duration = s.Duration,
                    CompletedAt = s.CompletedAt.Value
                })
                .ToListAsync();
        }

        public async Task<List<QuizResult>> GetRecentGamesAsync(int count = 20)
        {
            return await _context.QuizSessions
                .Include(s => s.Player)
                .Include(s => s.Category)
                .Where(s => s.IsCompleted)
                .OrderByDescending(s => s.CompletedAt)
                .Take(count)
                .Select(s => new QuizResult
                {
                    PlayerName = s.Player.FullName,
                    CategoryName = s.Category.Name,
                    TotalQuestions = s.TotalQuestions,
                    CorrectAnswers = s.CorrectAnswers,
                    Score = s.Score,
                    AccuracyPercentage = s.AccuracyPercentage,
                    Duration = s.Duration,
                    CompletedAt = s.CompletedAt.Value
                })
                .ToListAsync();
        }

        public async Task<List<CategoryStatistics>> GetCategoryStatisticsAsync()
        {
            var categories = await _context.Categories
                .Include(c => c.Questions)
                .Include(c => c.QuizSessions)
                .ToListAsync();

            return categories.Select(c =>
            {
                var completedSessions = c.QuizSessions.Where(s => s.IsCompleted).ToList();

                return new CategoryStatistics
                {
                    CategoryName = c.Name,
                    TotalQuestions = c.Questions.Count,
                    TimesPlayed = completedSessions.Count,
                    AverageScore = completedSessions.Any() ? completedSessions.Average(s => s.Score) : 0,
                    HighestScore = completedSessions.Any() ? completedSessions.Max(s => s.Score) : 0
                };
            }).ToList();
        }

        public async Task<List<PlayerStatistics>> GetLeaderboardAsync(int count = 10)
        {
            var players = await _context.Players
                .Include(p => p.QuizSessions)
                .ThenInclude(s => s.Category)
                .ToListAsync();

            var statistics = players
                .Select(p =>
                {
                    var sessions = p.QuizSessions.Where(s => s.IsCompleted).ToList();

                    if (!sessions.Any())
                        return null;

                    var favoriteCategory = sessions
                        .GroupBy(s => s.Category.Name)
                        .OrderByDescending(g => g.Count())
                        .First()
                        .Key;

                    return new PlayerStatistics
                    {
                        PlayerName = p.FullName,
                        TotalGamesPlayed = sessions.Count,
                        TotalScore = sessions.Sum(s => s.Score),
                        AverageScore = sessions.Average(s => s.Score),
                        AverageAccuracy = sessions.Average(s => s.AccuracyPercentage),
                        HighestScore = sessions.Max(s => s.Score),
                        FavoriteCategory = favoriteCategory
                    };
                })
                .Where(s => s != null)
                .OrderByDescending(s => s.TotalScore)
                .ThenByDescending(s => s.AverageScore)
                .Take(count)
                .ToList();

            return statistics;
        }

        public async Task<int> GetTotalGamesPlayedAsync()
        {
            return await _context.QuizSessions
                .Where(s => s.IsCompleted)
                .CountAsync();
        }

        public async Task<List<Player>> GetPlayersWithoutGamesAsync()
        {
            var playersWithGames = await _context.QuizSessions
                .Select(s => s.PlayerId)
                .Distinct()
                .ToListAsync();

            return await _context.Players
                .Where(p => !playersWithGames.Contains(p.Id))
                .OrderBy(p => p.LastName)
                .ThenBy(p => p.FirstName)
                .ToListAsync();
        }
    }
}