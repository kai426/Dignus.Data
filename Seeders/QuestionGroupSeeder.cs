using Dignus.Data.Models.Core;
using Dignus.Data.Models.Enums;
using Dignus.Data.Models.Questions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Dignus.Data.Seeders;

/// <summary>
/// Seeder for TestQuestionGroups and QuestionTemplates
/// Creates initial question groups for Portuguese, Math, and Interview tests
/// </summary>
public class QuestionGroupSeeder
{
    private readonly DignusContextNew _context;
    private readonly ILogger<QuestionGroupSeeder> _logger;

    public QuestionGroupSeeder(DignusContextNew context, ILogger<QuestionGroupSeeder> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Seed all question groups and questions
    /// </summary>
    public async Task SeedAsync()
    {
        _logger.LogInformation("Starting question group seeding...");

        await SeedPortugueseQuestionsAsync();
        await SeedMathQuestionsAsync();
        await SeedInterviewQuestionsAsync();

        _logger.LogInformation("Question group seeding completed successfully.");
    }

    #region Portuguese Questions

    private async Task SeedPortugueseQuestionsAsync()
    {
        // Check if Portuguese group already exists
        var existingGroup = await _context.TestQuestionGroups
            .FirstOrDefaultAsync(g => g.TestType == TestType.Portuguese && g.IsActive);

        if (existingGroup != null)
        {
            _logger.LogInformation("Portuguese question group already exists. Skipping.");
            return;
        }

        var now = DateTimeOffset.UtcNow;

        // Create Portuguese question group
        var portugueseGroup = new TestQuestionGroup
        {
            Id = Guid.NewGuid(),
            TestType = TestType.Portuguese,
            GroupName = "Portuguese: Default Comprehension Questions",
            Description = "Standard set of 3 comprehension questions about the reading text",
            DifficultyLevel = "medium",
            IsActive = true,
            CreatedAt = now
        };

        _context.TestQuestionGroups.Add(portugueseGroup);

        // Create 3 Portuguese questions
        var portugueseQuestions = new[]
        {
            new QuestionTemplate
            {
                Id = Guid.NewGuid(),
                TestType = TestType.Portuguese,
                TestQuestionGroupId = portugueseGroup.Id,
                GroupOrder = 1,
                QuestionText = "Qual é a ideia principal do texto que você acabou de ler? Explique em suas próprias palavras.",
                OptionsJson = null, // Video response, no multiple choice
                AllowMultipleAnswers = false,
                MaxAnswersAllowed = null,
                DifficultyLevel = "medium",
                CategoryTags = new[] { "comprehension", "main-idea" },
                EstimatedTimeSeconds = 180, // 3 minutes
                PointValue = 1.0m,
                IsActive = true,
                Version = 1,
                CreatedAt = now
            },
            new QuestionTemplate
            {
                Id = Guid.NewGuid(),
                TestType = TestType.Portuguese,
                TestQuestionGroupId = portugueseGroup.Id,
                GroupOrder = 2,
                QuestionText = "Identifique os personagens principais do texto e descreva suas características mais importantes.",
                OptionsJson = null,
                AllowMultipleAnswers = false,
                MaxAnswersAllowed = null,
                DifficultyLevel = "medium",
                CategoryTags = new[] { "comprehension", "character-analysis" },
                EstimatedTimeSeconds = 180,
                PointValue = 1.0m,
                IsActive = true,
                Version = 1,
                CreatedAt = now
            },
            new QuestionTemplate
            {
                Id = Guid.NewGuid(),
                TestType = TestType.Portuguese,
                TestQuestionGroupId = portugueseGroup.Id,
                GroupOrder = 3,
                QuestionText = "Qual é a sua opinião sobre o tema abordado no texto? Justifique sua resposta com argumentos claros.",
                OptionsJson = null,
                AllowMultipleAnswers = false,
                MaxAnswersAllowed = null,
                DifficultyLevel = "medium",
                CategoryTags = new[] { "comprehension", "critical-thinking", "opinion" },
                EstimatedTimeSeconds = 180,
                PointValue = 1.0m,
                IsActive = true,
                Version = 1,
                CreatedAt = now
            }
        };

        _context.QuestionTemplates.AddRange(portugueseQuestions);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Seeded Portuguese question group with {Count} questions", portugueseQuestions.Length);
    }

    #endregion

    #region Math Questions

    private async Task SeedMathQuestionsAsync()
    {
        // Check if Math group already exists
        var existingGroup = await _context.TestQuestionGroups
            .FirstOrDefaultAsync(g => g.TestType == TestType.Math && g.IsActive);

        if (existingGroup != null)
        {
            _logger.LogInformation("Math question group already exists. Skipping.");
            return;
        }

        var now = DateTimeOffset.UtcNow;

        // Create Math question group
        var mathGroup = new TestQuestionGroup
        {
            Id = Guid.NewGuid(),
            TestType = TestType.Math,
            GroupName = "Math: Default Problem-Solving Questions",
            Description = "Standard set of 2 math reasoning and calculation questions with video explanations",
            DifficultyLevel = "medium",
            IsActive = true,
            CreatedAt = now
        };

        _context.TestQuestionGroups.Add(mathGroup);

        // Create 2 Math questions
        var mathQuestions = new[]
        {
            new QuestionTemplate
            {
                Id = Guid.NewGuid(),
                TestType = TestType.Math,
                TestQuestionGroupId = mathGroup.Id,
                GroupOrder = 1,
                QuestionText = "Um produto teve seu preço aumentado em 20% e depois diminuído em 15%. Se o preço final é R$ 102,00, qual era o preço original? Resolva o problema e explique seu raciocínio em vídeo.",
                OptionsJson = null, // Video response with explanation
                AllowMultipleAnswers = false,
                MaxAnswersAllowed = null,
                DifficultyLevel = "medium",
                CategoryTags = new[] { "percentage", "calculation", "reasoning" },
                EstimatedTimeSeconds = 1320, // 22 minutes
                PointValue = 1.0m,
                IsActive = true,
                Version = 1,
                CreatedAt = now
            },
            new QuestionTemplate
            {
                Id = Guid.NewGuid(),
                TestType = TestType.Math,
                TestQuestionGroupId = mathGroup.Id,
                GroupOrder = 2,
                QuestionText = "Uma empresa produz 1200 unidades por dia. Se aumentar a produção em 25% no primeiro mês e depois reduzir em 10% no segundo mês, qual será a produção diária final? Mostre os cálculos e explique seu raciocínio em vídeo.",
                OptionsJson = null,
                AllowMultipleAnswers = false,
                MaxAnswersAllowed = null,
                DifficultyLevel = "medium",
                CategoryTags = new[] { "percentage", "calculation", "multi-step" },
                EstimatedTimeSeconds = 1380, // 23 minutes
                PointValue = 1.0m,
                IsActive = true,
                Version = 1,
                CreatedAt = now
            }
        };

        _context.QuestionTemplates.AddRange(mathQuestions);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Seeded Math question group with {Count} questions", mathQuestions.Length);
    }

    #endregion

    #region Interview Questions

    private async Task SeedInterviewQuestionsAsync()
    {
        // Check if Interview group already exists
        var existingGroup = await _context.TestQuestionGroups
            .FirstOrDefaultAsync(g => g.TestType == TestType.Interview && g.IsActive);

        if (existingGroup != null)
        {
            _logger.LogInformation("Interview question group already exists. Skipping.");
            return;
        }

        var now = DateTimeOffset.UtcNow;

        // Create Interview question group
        var interviewGroup = new TestQuestionGroup
        {
            Id = Guid.NewGuid(),
            TestType = TestType.Interview,
            GroupName = "Interview: Default Behavioral Questions",
            Description = "Standard set of 5 behavioral interview questions for candidate assessment",
            DifficultyLevel = "medium",
            IsActive = true,
            CreatedAt = now
        };

        _context.TestQuestionGroups.Add(interviewGroup);

        // Create 5 Interview questions
        var interviewQuestions = new[]
        {
            new QuestionTemplate
            {
                Id = Guid.NewGuid(),
                TestType = TestType.Interview,
                TestQuestionGroupId = interviewGroup.Id,
                GroupOrder = 1,
                QuestionText = "Conte-me sobre você: sua formação acadêmica, experiência profissional e o que o motiva nesta candidatura.",
                OptionsJson = null,
                AllowMultipleAnswers = false,
                MaxAnswersAllowed = null,
                DifficultyLevel = "easy",
                CategoryTags = new[] { "behavioral", "introduction", "motivation" },
                EstimatedTimeSeconds = 180, // 3 minutes
                PointValue = 1.0m,
                IsActive = true,
                Version = 1,
                CreatedAt = now
            },
            new QuestionTemplate
            {
                Id = Guid.NewGuid(),
                TestType = TestType.Interview,
                TestQuestionGroupId = interviewGroup.Id,
                GroupOrder = 2,
                QuestionText = "Descreva uma situação em que você teve que trabalhar sob pressão. Como você lidou com essa situação e qual foi o resultado?",
                OptionsJson = null,
                AllowMultipleAnswers = false,
                MaxAnswersAllowed = null,
                DifficultyLevel = "medium",
                CategoryTags = new[] { "behavioral", "stress-management", "problem-solving" },
                EstimatedTimeSeconds = 180,
                PointValue = 1.0m,
                IsActive = true,
                Version = 1,
                CreatedAt = now
            },
            new QuestionTemplate
            {
                Id = Guid.NewGuid(),
                TestType = TestType.Interview,
                TestQuestionGroupId = interviewGroup.Id,
                GroupOrder = 3,
                QuestionText = "Conte sobre uma vez em que você teve um conflito com um colega de trabalho. Como você resolveu essa situação?",
                OptionsJson = null,
                AllowMultipleAnswers = false,
                MaxAnswersAllowed = null,
                DifficultyLevel = "medium",
                CategoryTags = new[] { "behavioral", "conflict-resolution", "teamwork" },
                EstimatedTimeSeconds = 180,
                PointValue = 1.0m,
                IsActive = true,
                Version = 1,
                CreatedAt = now
            },
            new QuestionTemplate
            {
                Id = Guid.NewGuid(),
                TestType = TestType.Interview,
                TestQuestionGroupId = interviewGroup.Id,
                GroupOrder = 4,
                QuestionText = "Qual é a sua maior conquista profissional até o momento? Por que você considera isso uma conquista?",
                OptionsJson = null,
                AllowMultipleAnswers = false,
                MaxAnswersAllowed = null,
                DifficultyLevel = "medium",
                CategoryTags = new[] { "behavioral", "achievements", "self-awareness" },
                EstimatedTimeSeconds = 180,
                PointValue = 1.0m,
                IsActive = true,
                Version = 1,
                CreatedAt = now
            },
            new QuestionTemplate
            {
                Id = Guid.NewGuid(),
                TestType = TestType.Interview,
                TestQuestionGroupId = interviewGroup.Id,
                GroupOrder = 5,
                QuestionText = "Onde você se vê daqui a 5 anos? Quais são seus objetivos de carreira e como esta posição se alinha com esses objetivos?",
                OptionsJson = null,
                AllowMultipleAnswers = false,
                MaxAnswersAllowed = null,
                DifficultyLevel = "medium",
                CategoryTags = new[] { "behavioral", "career-goals", "long-term-vision" },
                EstimatedTimeSeconds = 180,
                PointValue = 1.0m,
                IsActive = true,
                Version = 1,
                CreatedAt = now
            }
        };

        _context.QuestionTemplates.AddRange(interviewQuestions);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Seeded Interview question group with {Count} questions", interviewQuestions.Length);
    }

    #endregion
}
