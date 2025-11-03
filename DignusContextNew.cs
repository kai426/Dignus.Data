using Microsoft.EntityFrameworkCore;
using Dignus.Data.Models;
using Dignus.Data.Models.Auth;
using Dignus.Data.Models.Consent;
using Dignus.Data.Models.Core;
using Dignus.Data.Models.Enums;
using Dignus.Data.Models.Questions;
using Dignus.Data.Models.Specialized;

namespace Dignus.Data;

/// <summary>
/// New unified DbContext for Dignus platform with improved schema design
/// </summary>
public class DignusContextNew : DbContext
{
    public DignusContextNew(DbContextOptions<DignusContextNew> options) : base(options)
    {
    }

    // Keep existing core entities
    public DbSet<Candidate> Candidates { get; set; }
    public DbSet<Recruiter> Recruiters { get; set; }
    public DbSet<Job> Jobs { get; set; }
    public DbSet<JobTag> JobTags { get; set; }
    public DbSet<JobApplication> JobApplications { get; set; }
    public DbSet<Evaluation> Evaluations { get; set; }
    public DbSet<Tag> Tags { get; set; }

    // Authentication
    public DbSet<CandidateAuthToken> CandidateAuthTokens { get; set; }

    // Consent
    public DbSet<CandidateConsent> CandidateConsents { get; set; }

    // New unified test system
    public DbSet<QuestionTemplate> QuestionTemplates { get; set; }
    public DbSet<QuestionAnswer> QuestionAnswers { get; set; }
    public DbSet<TestQuestionGroup> TestQuestionGroups { get; set; }
    public DbSet<TestInstance> TestInstances { get; set; }
    public DbSet<TestQuestionSnapshot> TestQuestionSnapshots { get; set; }
    public DbSet<TestVideoResponse> TestVideoResponses { get; set; }
    public DbSet<TestQuestionResponse> TestQuestionResponses { get; set; }

    // Specialized entities
    public DbSet<PortugueseReadingText> PortugueseReadingTexts { get; set; }
    public DbSet<VisualRetentionPattern> VisualRetentionPatterns { get; set; }
    public DbSet<VisualRetentionSelection> VisualRetentionSelections { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Explicitly ignore old test entities from legacy schema
        // These are still in Candidate navigation properties but belong to DignusContext only
        IgnoreOldTestEntities(modelBuilder);

        // Configure existing entities (keep your current configurations)
        ConfigureExistingEntities(modelBuilder);

        // Configure new unified test system
        ConfigureQuestionTemplates(modelBuilder);
        ConfigureQuestionAnswers(modelBuilder);
        ConfigureTestQuestionGroups(modelBuilder);
        ConfigureTestInstances(modelBuilder);
        ConfigureTestQuestionSnapshots(modelBuilder);
        ConfigureTestVideoResponses(modelBuilder);
        ConfigureTestQuestionResponses(modelBuilder);

        // Configure specialized entities
        ConfigurePortugueseReadingTexts(modelBuilder);
        ConfigureVisualRetentionPatterns(modelBuilder);
        ConfigureVisualRetentionSelections(modelBuilder);

        // Configure authentication entities
        ConfigureCandidateAuthTokens(modelBuilder);

        // Configure consent entities
        ConfigureCandidateConsents(modelBuilder);
    }

    #region Ignore Old Test Entities

    private void IgnoreOldTestEntities(ModelBuilder modelBuilder)
    {
        // Old test entities have been removed from the codebase
        // VideoInterview and AudioSubmission models deleted - no longer needed
    }

    #endregion

    #region Existing Entities Configuration

    private void ConfigureExistingEntities(ModelBuilder modelBuilder)
    {
        // Candidate
        modelBuilder.Entity<Candidate>(entity =>
        {
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasIndex(e => e.Cpf).IsUnique();
            entity.Property(e => e.Cpf).HasMaxLength(11);
            entity.Property(e => e.Status).HasConversion<int>();

            entity.HasOne(c => c.Recruiter)
                  .WithMany()
                  .HasForeignKey("RecruiterId")
                  .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(c => c.Job)
                  .WithMany()
                  .HasForeignKey("JobId")
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Recruiter
        modelBuilder.Entity<Recruiter>(entity =>
        {
            entity.HasIndex(e => e.Email).IsUnique();
        });

        // Evaluation
        modelBuilder.Entity<Evaluation>(entity =>
        {
            entity.HasOne(e => e.Candidate)
                  .WithOne(c => c.Evaluation)
                  .HasForeignKey<Evaluation>("CandidateId")
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Tag
        modelBuilder.Entity<Tag>(entity =>
        {
            entity.HasIndex(e => e.Name).IsUnique();
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Color).HasMaxLength(7);
            entity.Property(e => e.Icon).HasMaxLength(50);

            entity.HasMany(t => t.Candidates)
                  .WithMany(c => c.Tags)
                  .UsingEntity("CandidateTags");
        });

        // Job
        modelBuilder.Entity<Job>(entity =>
        {
            entity.Property(e => e.Name).HasMaxLength(200);
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.Company).HasMaxLength(200);
            entity.Property(e => e.Owner).HasMaxLength(200);
            entity.Property(e => e.Location).HasMaxLength(500);

            entity.HasMany(j => j.JobTags)
                  .WithOne(jt => jt.Job)
                  .HasForeignKey(jt => jt.JobId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(j => j.JobApplications)
                  .WithOne(ja => ja.Job)
                  .HasForeignKey(ja => ja.JobId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // JobTag
        modelBuilder.Entity<JobTag>(entity =>
        {
            entity.Property(e => e.Label).HasMaxLength(100);
            entity.Property(e => e.Tone).HasMaxLength(20);
        });

        // JobApplication
        modelBuilder.Entity<JobApplication>(entity =>
        {
            entity.Property(e => e.Status).HasMaxLength(50);

            entity.HasOne(ja => ja.Candidate)
                  .WithMany()
                  .HasForeignKey(ja => ja.CandidateId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }

    #endregion

    #region Question Templates Configuration

    private void ConfigureQuestionTemplates(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<QuestionTemplate>(entity =>
        {
            // Primary key
            entity.HasKey(e => e.Id);

            // Indexes
            entity.HasIndex(e => new { e.TestType, e.IsActive })
                .HasDatabaseName("IX_QuestionTemplates_TestType_IsActive");

            entity.HasIndex(e => e.DifficultyLevel)
                .HasDatabaseName("IX_QuestionTemplates_DifficultyLevel");

            entity.HasIndex(e => e.CategoryTags)
                .HasDatabaseName("IX_QuestionTemplates_CategoryTags");

            entity.HasIndex(e => new { e.TestQuestionGroupId, e.GroupOrder })
                .HasDatabaseName("IX_QuestionTemplates_GroupId_Order");

            // Property configurations
            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()");

            entity.Property(e => e.TestType)
                .HasConversion<int>()
                .IsRequired();

            entity.Property(e => e.QuestionText)
                .IsRequired();

            entity.Property(e => e.OptionsJson)
                .HasColumnType("jsonb");

            entity.Property(e => e.DifficultyLevel)
                .HasMaxLength(20)
                .IsRequired()
                .HasDefaultValue("medium");

            entity.Property(e => e.PointValue)
                .HasPrecision(4, 2)
                .HasDefaultValue(1.00m);

            entity.Property(e => e.Version)
                .HasDefaultValue(1);

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("NOW()")
                .IsRequired();

            // Relationships
            entity.HasOne(e => e.CreatedBy)
                .WithMany()
                .HasForeignKey(e => e.CreatedByRecruiterId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.Answer)
                .WithOne(a => a.QuestionTemplate)
                .HasForeignKey<QuestionAnswer>(a => a.QuestionTemplateId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.QuestionGroup)
                .WithMany(g => g.Questions)
                .HasForeignKey(e => e.TestQuestionGroupId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }

    #endregion

    #region Question Answers Configuration

    private void ConfigureQuestionAnswers(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<QuestionAnswer>(entity =>
        {
            // Primary key (FK to QuestionTemplate)
            entity.HasKey(e => e.QuestionTemplateId);

            // Property configurations
            entity.Property(e => e.ExpectedAnswerGuideJson)
                .HasColumnType("jsonb");

            entity.Property(e => e.AcceptableVariationsJson)
                .HasColumnType("jsonb");

            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("NOW()")
                .IsRequired();

            // Relationships
            entity.HasOne(e => e.UpdatedBy)
                .WithMany()
                .HasForeignKey(e => e.UpdatedByRecruiterId)
                .OnDelete(DeleteBehavior.SetNull);

            // SECURITY: Global query filter to prevent accidental exposure
            // This ensures QuestionAnswer is NEVER included in queries by default
            // Use .IgnoreQueryFilters() explicitly when grading service needs access
            entity.HasQueryFilter(qa => false);
        });
    }

    #endregion

    #region Test Question Groups Configuration

    private void ConfigureTestQuestionGroups(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TestQuestionGroup>(entity =>
        {
            // Primary key
            entity.HasKey(e => e.Id);

            // Unique constraint: only ONE active group per test type
            entity.HasIndex(e => new { e.TestType, e.IsActive })
                .IsUnique()
                .HasFilter("\"IsActive\" = true")
                .HasDatabaseName("UX_TestQuestionGroups_TestType_Active");

            // Indexes
            entity.HasIndex(e => e.TestType)
                .HasDatabaseName("IX_TestQuestionGroups_TestType");

            entity.HasIndex(e => e.IsActive)
                .HasDatabaseName("IX_TestQuestionGroups_IsActive");

            // Property configurations
            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()");

            entity.Property(e => e.TestType)
                .HasConversion<int>()
                .IsRequired();

            entity.Property(e => e.GroupName)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(e => e.Description)
                .HasMaxLength(1000);

            entity.Property(e => e.DifficultyLevel)
                .HasMaxLength(20);

            entity.Property(e => e.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("NOW()")
                .IsRequired();

            // Check constraint for TestType enum
            entity.ToTable(t => t.HasCheckConstraint(
                "CK_TestQuestionGroups_TestType",
                "\"TestType\" IN (1, 2, 3, 4, 5)"));
        });
    }

    #endregion

    #region Test Instances Configuration

    private void ConfigureTestInstances(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TestInstance>(entity =>
        {
            // Primary key
            entity.HasKey(e => e.Id);

            // Unique constraint: one active test per type per candidate
            entity.HasIndex(e => new { e.CandidateId, e.TestType })
                .IsUnique()
                .HasDatabaseName("UX_TestInstances_Candidate_TestType");

            // Indexes for common queries
            entity.HasIndex(e => e.CandidateId)
                .HasDatabaseName("IX_TestInstances_CandidateId");

            entity.HasIndex(e => e.Status)
                .HasDatabaseName("IX_TestInstances_Status");

            entity.HasIndex(e => e.TestType)
                .HasDatabaseName("IX_TestInstances_TestType");

            entity.HasIndex(e => e.CreatedAt)
                .HasDatabaseName("IX_TestInstances_CreatedAt");

            // Property configurations
            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()");

            entity.Property(e => e.TestType)
                .HasConversion<int>()
                .IsRequired();

            entity.Property(e => e.Status)
                .HasConversion<int>()
                .HasDefaultValue(TestStatus.NotStarted)
                .IsRequired();

            entity.Property(e => e.Score)
                .HasPrecision(5, 2);

            entity.Property(e => e.RawScore)
                .HasPrecision(5, 2);

            entity.Property(e => e.MaxPossibleScore)
                .HasPrecision(5, 2);

            entity.Property(e => e.TestConfigVersion)
                .HasDefaultValue(1);

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("NOW()")
                .IsRequired();

            entity.Property(e => e.MetadataJson)
                .HasColumnType("jsonb");

            // Check constraint for TestType enum
            entity.ToTable(t => t.HasCheckConstraint(
                "CK_TestInstances_TestType",
                "\"TestType\" IN (1, 2, 3, 4, 5)"));

            // Relationships
            entity.HasOne(e => e.Candidate)
                .WithMany()
                .HasForeignKey(e => e.CandidateId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            entity.HasOne(e => e.PortugueseReadingText)
                .WithMany()
                .HasForeignKey(e => e.PortugueseReadingTextId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }

    #endregion

    #region Test Question Snapshots Configuration

    private void ConfigureTestQuestionSnapshots(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TestQuestionSnapshot>(entity =>
        {
            // Primary key
            entity.HasKey(e => e.Id);

            // Unique constraint: one snapshot per question order per test
            entity.HasIndex(e => new { e.TestInstanceId, e.QuestionOrder })
                .IsUnique()
                .HasDatabaseName("UX_TestQuestionSnapshots_Test_Order");

            // Indexes
            entity.HasIndex(e => e.TestInstanceId)
                .HasDatabaseName("IX_TestQuestionSnapshots_TestInstanceId");

            entity.HasIndex(e => e.QuestionTemplateId)
                .HasDatabaseName("IX_TestQuestionSnapshots_QuestionTemplateId");

            // Property configurations
            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()");

            entity.Property(e => e.QuestionText)
                .IsRequired();

            entity.Property(e => e.OptionsJson)
                .HasColumnType("jsonb");

            entity.Property(e => e.PointValue)
                .HasPrecision(4, 2)
                .IsRequired();

            entity.Property(e => e.ExpectedAnswerGuideSnapshot)
                .HasColumnType("jsonb");

            // Relationships
            entity.HasOne(e => e.TestInstance)
                .WithMany(t => t.QuestionSnapshots)
                .HasForeignKey(e => e.TestInstanceId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            entity.HasOne(e => e.QuestionTemplate)
                .WithMany(qt => qt.Snapshots)
                .HasForeignKey(e => e.QuestionTemplateId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }

    #endregion

    #region Test Video Responses Configuration

    private void ConfigureTestVideoResponses(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TestVideoResponse>(entity =>
        {
            // Primary key
            entity.HasKey(e => e.Id);

            // Unique constraint: one video per question number per test
            entity.HasIndex(e => new { e.TestInstanceId, e.QuestionNumber })
                .IsUnique()
                .HasDatabaseName("UX_TestVideoResponses_Test_QuestionNumber");

            // Indexes
            entity.HasIndex(e => e.TestInstanceId)
                .HasDatabaseName("IX_TestVideoResponses_TestInstanceId");

            entity.HasIndex(e => e.QuestionSnapshotId)
                .HasDatabaseName("IX_TestVideoResponses_QuestionSnapshotId");

            entity.HasIndex(e => e.CandidateId)
                .HasDatabaseName("IX_TestVideoResponses_CandidateId");

            entity.HasIndex(e => e.UploadedAt)
                .HasDatabaseName("IX_TestVideoResponses_UploadedAt");

            // Property configurations
            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()");

            entity.Property(e => e.ResponseType)
                .HasConversion<int>();

            entity.Property(e => e.BlobUrl)
                .HasMaxLength(1000)
                .IsRequired();

            entity.Property(e => e.BlobContainerPath)
                .HasMaxLength(500);

            entity.Property(e => e.UploadedAt)
                .HasDefaultValueSql("NOW()")
                .IsRequired();

            // AI Analysis fields
            entity.Property(e => e.Score)
                .HasMaxLength(50);

            entity.Property(e => e.Feedback);

            entity.Property(e => e.Verdict)
                .HasMaxLength(50);

            // Check constraint for ResponseType enum
            entity.ToTable(t => t.HasCheckConstraint(
                "CK_TestVideoResponses_ResponseType",
                "\"ResponseType\" IS NULL OR \"ResponseType\" IN (1, 2)"));

            // Relationships
            entity.HasOne(e => e.TestInstance)
                .WithMany(t => t.VideoResponses)
                .HasForeignKey(e => e.TestInstanceId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            entity.HasOne(e => e.QuestionSnapshot)
                .WithMany(qs => qs.VideoResponses)
                .HasForeignKey(e => e.QuestionSnapshotId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.Candidate)
                .WithMany()
                .HasForeignKey(e => e.CandidateId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
        });
    }

    #endregion

    #region Test Question Responses Configuration

    private void ConfigureTestQuestionResponses(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TestQuestionResponse>(entity =>
        {
            // Primary key
            entity.HasKey(e => e.Id);

            // Unique constraint: one response per question snapshot per test
            entity.HasIndex(e => new { e.TestInstanceId, e.QuestionSnapshotId })
                .IsUnique()
                .HasDatabaseName("UX_TestQuestionResponses_Test_Question");

            // Indexes
            entity.HasIndex(e => e.TestInstanceId)
                .HasDatabaseName("IX_TestQuestionResponses_TestInstanceId");

            entity.HasIndex(e => e.QuestionSnapshotId)
                .HasDatabaseName("IX_TestQuestionResponses_QuestionSnapshotId");

            entity.HasIndex(e => e.CandidateId)
                .HasDatabaseName("IX_TestQuestionResponses_CandidateId");

            // Property configurations
            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()");

            entity.Property(e => e.SelectedAnswersJson)
                .HasColumnType("jsonb")
                .IsRequired();

            entity.Property(e => e.AnsweredAt)
                .HasDefaultValueSql("NOW()")
                .IsRequired();

            entity.Property(e => e.PointsEarned)
                .HasPrecision(4, 2);

            // Relationships
            entity.HasOne(e => e.TestInstance)
                .WithMany(t => t.QuestionResponses)
                .HasForeignKey(e => e.TestInstanceId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            entity.HasOne(e => e.QuestionSnapshot)
                .WithMany(qs => qs.QuestionResponses)
                .HasForeignKey(e => e.QuestionSnapshotId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            entity.HasOne(e => e.Candidate)
                .WithMany()
                .HasForeignKey(e => e.CandidateId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
        });
    }

    #endregion

    #region Portuguese Reading Texts Configuration

    private void ConfigurePortugueseReadingTexts(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PortugueseReadingText>(entity =>
        {
            // Primary key
            entity.HasKey(e => e.Id);

            // Indexes
            entity.HasIndex(e => new { e.DifficultyLevel, e.IsActive })
                .HasDatabaseName("IX_PortugueseReadingTexts_Difficulty_IsActive");

            // Property configurations
            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()");

            entity.Property(e => e.Title)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(e => e.Content)
                .IsRequired();

            entity.Property(e => e.AuthorName)
                .HasMaxLength(200);

            entity.Property(e => e.DifficultyLevel)
                .HasMaxLength(20)
                .IsRequired()
                .HasDefaultValue("medium");

            entity.Property(e => e.EstimatedReadingTimeMinutes)
                .HasDefaultValue(3);

            entity.Property(e => e.IsActive)
                .HasDefaultValue(true);

            entity.Property(e => e.Version)
                .HasDefaultValue(1);

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("NOW()")
                .IsRequired();
        });
    }

    #endregion

    #region Visual Retention Patterns Configuration

    private void ConfigureVisualRetentionPatterns(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<VisualRetentionPattern>(entity =>
        {
            // Primary key
            entity.HasKey(e => e.Id);

            // Indexes
            entity.HasIndex(e => new { e.DifficultyLevel, e.IsActive })
                .HasDatabaseName("IX_VisualRetentionPatterns_Difficulty_IsActive");

            // Property configurations
            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()");

            entity.Property(e => e.PatternImageUrl)
                .HasMaxLength(1000)
                .IsRequired();

            entity.Property(e => e.IsActive)
                .HasDefaultValue(true);

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("NOW()")
                .IsRequired();

            // Check constraint for difficulty level
            entity.ToTable(t => t.HasCheckConstraint(
                "CK_VisualRetentionPatterns_DifficultyLevel",
                "\"DifficultyLevel\" BETWEEN 1 AND 5"));
        });
    }

    #endregion

    #region Visual Retention Selections Configuration

    private void ConfigureVisualRetentionSelections(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<VisualRetentionSelection>(entity =>
        {
            // Primary key
            entity.HasKey(e => e.Id);

            // Unique constraint: one selection per sequence number per test
            entity.HasIndex(e => new { e.TestInstanceId, e.PatternSequenceNumber })
                .IsUnique()
                .HasDatabaseName("UX_VisualRetentionSelections_Test_Sequence");

            // Indexes
            entity.HasIndex(e => e.TestInstanceId)
                .HasDatabaseName("IX_VisualRetentionSelections_TestInstanceId");

            // Property configurations
            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()");

            entity.Property(e => e.AnsweredAt)
                .HasDefaultValueSql("NOW()")
                .IsRequired();

            // Relationships
            entity.HasOne(e => e.TestInstance)
                .WithMany(t => t.VisualRetentionSelections)
                .HasForeignKey(e => e.TestInstanceId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            entity.HasOne(e => e.SelectedPattern)
                .WithMany(p => p.CandidateSelections)
                .HasForeignKey(e => e.SelectedPatternId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.CorrectPattern)
                .WithMany(p => p.CorrectSelections)
                .HasForeignKey(e => e.CorrectPatternId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();
        });
    }

    #endregion

    #region Authentication Configuration

    private void ConfigureCandidateAuthTokens(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CandidateAuthToken>(entity =>
        {
            entity.ToTable("CandidateAuthTokens");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.CPF)
                .IsRequired()
                .HasMaxLength(11);

            entity.Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(e => e.TokenCode)
                .IsRequired()
                .HasMaxLength(6);

            entity.Property(e => e.CreatedAt)
                .IsRequired();

            entity.HasIndex(e => e.CPF)
                .HasDatabaseName("IX_CandidateAuthTokens_CPF");

            entity.HasIndex(e => new { e.CPF, e.IsUsed })
                .HasDatabaseName("IX_CandidateAuthTokens_CPF_IsUsed");
        });
    }

    #endregion

    #region Consent Configuration

    private void ConfigureCandidateConsents(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CandidateConsent>(entity =>
        {
            entity.ToTable("CandidateConsents");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.CPF)
                .IsRequired()
                .HasMaxLength(11);

            entity.Property(e => e.PrivacyPolicyVersion)
                .HasMaxLength(20);

            entity.HasOne(e => e.Candidate)
                .WithMany()
                .HasForeignKey(e => e.CandidateId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => e.CandidateId)
                .HasDatabaseName("IX_CandidateConsents_CandidateId");

            entity.HasIndex(e => e.CPF)
                .HasDatabaseName("IX_CandidateConsents_CPF");
        });
    }

    #endregion
}
