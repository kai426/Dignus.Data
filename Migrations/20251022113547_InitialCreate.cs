using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Dignus.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CandidateAuthTokens",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CPF = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: false),
                    Email = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    TokenCode = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: false),
                    ExpiresAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    IsUsed = table.Column<bool>(type: "boolean", nullable: false),
                    FailedAttempts = table.Column<int>(type: "integer", nullable: false),
                    LockedUntil = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UsedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    IpAddress = table.Column<string>(type: "character varying(45)", maxLength: 45, nullable: true),
                    UserAgent = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CandidateAuthTokens", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Jobs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    Requirements = table.Column<string>(type: "text", nullable: true),
                    Location = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Company = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    PublishedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ExpiresAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Owner = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Jobs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PortugueseReadingTexts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Content = table.Column<string>(type: "text", nullable: false),
                    AuthorName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    SourceAttribution = table.Column<string>(type: "text", nullable: true),
                    DifficultyLevel = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "medium"),
                    EstimatedReadingTimeMinutes = table.Column<int>(type: "integer", nullable: false, defaultValue: 3),
                    WordCount = table.Column<int>(type: "integer", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    Version = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PortugueseReadingTexts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Recruiters",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Email = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Recruiters", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Tags",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Color = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: true),
                    Icon = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tags", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TestQuestionGroups",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    TestType = table.Column<int>(type: "integer", nullable: false),
                    GroupName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    DifficultyLevel = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedByRecruiterId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestQuestionGroups", x => x.Id);
                    table.CheckConstraint("CK_TestQuestionGroups_TestType", "\"TestType\" IN (1, 2, 3, 4, 5)");
                });

            migrationBuilder.CreateTable(
                name: "VisualRetentionPatterns",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    PatternImageUrl = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    DifficultyLevel = table.Column<int>(type: "integer", nullable: false),
                    SequenceOrder = table.Column<int>(type: "integer", nullable: false),
                    DurationMs = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VisualRetentionPatterns", x => x.Id);
                    table.CheckConstraint("CK_VisualRetentionPatterns_DifficultyLevel", "\"DifficultyLevel\" BETWEEN 1 AND 5");
                });

            migrationBuilder.CreateTable(
                name: "JobTags",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    JobId = table.Column<Guid>(type: "uuid", nullable: false),
                    Label = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Tone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobTags", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobTags_Jobs_JobId",
                        column: x => x.JobId,
                        principalTable: "Jobs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Candidates",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Cpf = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: false),
                    Email = table.Column<string>(type: "text", nullable: false),
                    Phone = table.Column<string>(type: "text", nullable: true),
                    BirthDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    JobId = table.Column<Guid>(type: "uuid", nullable: false),
                    RecruiterId = table.Column<Guid>(type: "uuid", nullable: false),
                    GupyId = table.Column<string>(type: "text", nullable: true),
                    GupyLastSync = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    HasAcceptedLGPD = table.Column<bool>(type: "boolean", nullable: false),
                    LGPDAcceptedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Candidates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Candidates_Jobs_JobId",
                        column: x => x.JobId,
                        principalTable: "Jobs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Candidates_Recruiters_RecruiterId",
                        column: x => x.RecruiterId,
                        principalTable: "Recruiters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "QuestionTemplates",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    TestType = table.Column<int>(type: "integer", nullable: false),
                    QuestionText = table.Column<string>(type: "text", nullable: false),
                    OptionsJson = table.Column<string>(type: "jsonb", nullable: true),
                    AllowMultipleAnswers = table.Column<bool>(type: "boolean", nullable: false),
                    MaxAnswersAllowed = table.Column<int>(type: "integer", nullable: true),
                    DifficultyLevel = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "medium"),
                    CategoryTags = table.Column<string[]>(type: "text[]", nullable: true),
                    EstimatedTimeSeconds = table.Column<int>(type: "integer", nullable: true),
                    PointValue = table.Column<decimal>(type: "numeric(4,2)", precision: 4, scale: 2, nullable: false, defaultValue: 1.00m),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedByRecruiterId = table.Column<Guid>(type: "uuid", nullable: true),
                    TestQuestionGroupId = table.Column<Guid>(type: "uuid", nullable: true),
                    GroupOrder = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuestionTemplates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QuestionTemplates_Recruiters_CreatedByRecruiterId",
                        column: x => x.CreatedByRecruiterId,
                        principalTable: "Recruiters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_QuestionTemplates_TestQuestionGroups_TestQuestionGroupId",
                        column: x => x.TestQuestionGroupId,
                        principalTable: "TestQuestionGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "CandidateConsents",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CandidateId = table.Column<Guid>(type: "uuid", nullable: false),
                    CPF = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: false),
                    AcceptedPrivacyPolicy = table.Column<bool>(type: "boolean", nullable: false),
                    PrivacyPolicyAcceptedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    PrivacyPolicyVersion = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    AcceptedDataSharing = table.Column<bool>(type: "boolean", nullable: false),
                    DataSharingAcceptedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    AcceptedCreditAnalysis = table.Column<bool>(type: "boolean", nullable: false),
                    CreditAnalysisAcceptedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    IpAddress = table.Column<string>(type: "character varying(45)", maxLength: 45, nullable: true),
                    UserAgent = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CandidateConsents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CandidateConsents_Candidates_CandidateId",
                        column: x => x.CandidateId,
                        principalTable: "Candidates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CandidateTags",
                columns: table => new
                {
                    CandidatesId = table.Column<Guid>(type: "uuid", nullable: false),
                    TagsId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CandidateTags", x => new { x.CandidatesId, x.TagsId });
                    table.ForeignKey(
                        name: "FK_CandidateTags_Candidates_CandidatesId",
                        column: x => x.CandidatesId,
                        principalTable: "Candidates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CandidateTags_Tags_TagsId",
                        column: x => x.TagsId,
                        principalTable: "Tags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Evaluations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PortugueseTestFeedback = table.Column<int>(type: "integer", nullable: true),
                    MathTestFeedback = table.Column<string>(type: "text", nullable: true),
                    VideoInterviewFeedback = table.Column<string>(type: "text", nullable: true),
                    PsychologyTestFeedback = table.Column<string>(type: "text", nullable: true),
                    EvaluatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CandidateId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Evaluations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Evaluations_Candidates_CandidateId",
                        column: x => x.CandidateId,
                        principalTable: "Candidates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "JobApplications",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    JobId = table.Column<Guid>(type: "uuid", nullable: false),
                    CandidateId = table.Column<Guid>(type: "uuid", nullable: false),
                    CoverLetter = table.Column<string>(type: "text", nullable: true),
                    AdditionalDocuments = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    AppliedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobApplications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobApplications_Candidates_CandidateId",
                        column: x => x.CandidateId,
                        principalTable: "Candidates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_JobApplications_Jobs_JobId",
                        column: x => x.JobId,
                        principalTable: "Jobs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TestInstances",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    TestType = table.Column<int>(type: "integer", nullable: false),
                    CandidateId = table.Column<Guid>(type: "uuid", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                    Score = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: true),
                    RawScore = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: true),
                    MaxPossibleScore = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: true),
                    StartedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CompletedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    DurationSeconds = table.Column<int>(type: "integer", nullable: true),
                    TimeLimitSeconds = table.Column<int>(type: "integer", nullable: true),
                    TestConfigVersion = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    MetadataJson = table.Column<string>(type: "jsonb", nullable: true),
                    PortugueseReadingTextId = table.Column<Guid>(type: "uuid", nullable: true),
                    PortugueseReadingTextVersion = table.Column<int>(type: "integer", nullable: true),
                    PortugueseReadingTextId1 = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestInstances", x => x.Id);
                    table.CheckConstraint("CK_TestInstances_TestType", "\"TestType\" IN (1, 2, 3, 4, 5)");
                    table.ForeignKey(
                        name: "FK_TestInstances_Candidates_CandidateId",
                        column: x => x.CandidateId,
                        principalTable: "Candidates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TestInstances_PortugueseReadingTexts_PortugueseReadingTextId",
                        column: x => x.PortugueseReadingTextId,
                        principalTable: "PortugueseReadingTexts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_TestInstances_PortugueseReadingTexts_PortugueseReadingTextI~",
                        column: x => x.PortugueseReadingTextId1,
                        principalTable: "PortugueseReadingTexts",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "QuestionAnswers",
                columns: table => new
                {
                    QuestionTemplateId = table.Column<Guid>(type: "uuid", nullable: false),
                    CorrectAnswer = table.Column<string>(type: "text", nullable: true),
                    ExpectedAnswerGuideJson = table.Column<string>(type: "jsonb", nullable: true),
                    GradingNotesMarkdown = table.Column<string>(type: "text", nullable: true),
                    AcceptableVariationsJson = table.Column<string>(type: "jsonb", nullable: true),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    UpdatedByRecruiterId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuestionAnswers", x => x.QuestionTemplateId);
                    table.ForeignKey(
                        name: "FK_QuestionAnswers_QuestionTemplates_QuestionTemplateId",
                        column: x => x.QuestionTemplateId,
                        principalTable: "QuestionTemplates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_QuestionAnswers_Recruiters_UpdatedByRecruiterId",
                        column: x => x.UpdatedByRecruiterId,
                        principalTable: "Recruiters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "TestQuestionSnapshots",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    TestInstanceId = table.Column<Guid>(type: "uuid", nullable: false),
                    QuestionTemplateId = table.Column<Guid>(type: "uuid", nullable: true),
                    QuestionTemplateVersion = table.Column<int>(type: "integer", nullable: false),
                    QuestionText = table.Column<string>(type: "text", nullable: false),
                    OptionsJson = table.Column<string>(type: "jsonb", nullable: true),
                    AllowMultipleAnswers = table.Column<bool>(type: "boolean", nullable: false),
                    MaxAnswersAllowed = table.Column<int>(type: "integer", nullable: true),
                    QuestionOrder = table.Column<int>(type: "integer", nullable: false),
                    PointValue = table.Column<decimal>(type: "numeric(4,2)", precision: 4, scale: 2, nullable: false),
                    EstimatedTimeSeconds = table.Column<int>(type: "integer", nullable: true),
                    CorrectAnswerSnapshot = table.Column<string>(type: "text", nullable: true),
                    ExpectedAnswerGuideSnapshot = table.Column<string>(type: "jsonb", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestQuestionSnapshots", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TestQuestionSnapshots_QuestionTemplates_QuestionTemplateId",
                        column: x => x.QuestionTemplateId,
                        principalTable: "QuestionTemplates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_TestQuestionSnapshots_TestInstances_TestInstanceId",
                        column: x => x.TestInstanceId,
                        principalTable: "TestInstances",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VisualRetentionSelections",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    TestInstanceId = table.Column<Guid>(type: "uuid", nullable: false),
                    PatternSequenceNumber = table.Column<int>(type: "integer", nullable: false),
                    SelectedPatternId = table.Column<Guid>(type: "uuid", nullable: true),
                    CorrectPatternId = table.Column<Guid>(type: "uuid", nullable: false),
                    IsCorrect = table.Column<bool>(type: "boolean", nullable: false),
                    ResponseTimeMs = table.Column<int>(type: "integer", nullable: true),
                    AnsweredAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VisualRetentionSelections", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VisualRetentionSelections_TestInstances_TestInstanceId",
                        column: x => x.TestInstanceId,
                        principalTable: "TestInstances",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VisualRetentionSelections_VisualRetentionPatterns_CorrectPa~",
                        column: x => x.CorrectPatternId,
                        principalTable: "VisualRetentionPatterns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VisualRetentionSelections_VisualRetentionPatterns_SelectedP~",
                        column: x => x.SelectedPatternId,
                        principalTable: "VisualRetentionPatterns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "TestQuestionResponses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    TestInstanceId = table.Column<Guid>(type: "uuid", nullable: false),
                    QuestionSnapshotId = table.Column<Guid>(type: "uuid", nullable: false),
                    SelectedAnswersJson = table.Column<string>(type: "jsonb", nullable: false),
                    ResponseTimeMs = table.Column<int>(type: "integer", nullable: true),
                    AnsweredAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    IsCorrect = table.Column<bool>(type: "boolean", nullable: true),
                    PointsEarned = table.Column<decimal>(type: "numeric(4,2)", precision: 4, scale: 2, nullable: true),
                    CandidateId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestQuestionResponses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TestQuestionResponses_Candidates_CandidateId",
                        column: x => x.CandidateId,
                        principalTable: "Candidates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TestQuestionResponses_TestInstances_TestInstanceId",
                        column: x => x.TestInstanceId,
                        principalTable: "TestInstances",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TestQuestionResponses_TestQuestionSnapshots_QuestionSnapsho~",
                        column: x => x.QuestionSnapshotId,
                        principalTable: "TestQuestionSnapshots",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TestVideoResponses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    TestInstanceId = table.Column<Guid>(type: "uuid", nullable: false),
                    QuestionSnapshotId = table.Column<Guid>(type: "uuid", nullable: true),
                    QuestionNumber = table.Column<int>(type: "integer", nullable: false),
                    ResponseType = table.Column<int>(type: "integer", nullable: true),
                    BlobUrl = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    BlobContainerPath = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    FileSizeBytes = table.Column<long>(type: "bigint", nullable: false),
                    UploadedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    CandidateId = table.Column<Guid>(type: "uuid", nullable: false),
                    Score = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Feedback = table.Column<string>(type: "text", nullable: true),
                    Verdict = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    AnalyzedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestVideoResponses", x => x.Id);
                    table.CheckConstraint("CK_TestVideoResponses_ResponseType", "\"ResponseType\" IS NULL OR \"ResponseType\" IN (1, 2)");
                    table.ForeignKey(
                        name: "FK_TestVideoResponses_Candidates_CandidateId",
                        column: x => x.CandidateId,
                        principalTable: "Candidates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TestVideoResponses_TestInstances_TestInstanceId",
                        column: x => x.TestInstanceId,
                        principalTable: "TestInstances",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TestVideoResponses_TestQuestionSnapshots_QuestionSnapshotId",
                        column: x => x.QuestionSnapshotId,
                        principalTable: "TestQuestionSnapshots",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CandidateAuthTokens_CPF",
                table: "CandidateAuthTokens",
                column: "CPF");

            migrationBuilder.CreateIndex(
                name: "IX_CandidateAuthTokens_CPF_IsUsed",
                table: "CandidateAuthTokens",
                columns: new[] { "CPF", "IsUsed" });

            migrationBuilder.CreateIndex(
                name: "IX_CandidateConsents_CandidateId",
                table: "CandidateConsents",
                column: "CandidateId");

            migrationBuilder.CreateIndex(
                name: "IX_CandidateConsents_CPF",
                table: "CandidateConsents",
                column: "CPF");

            migrationBuilder.CreateIndex(
                name: "IX_Candidates_Cpf",
                table: "Candidates",
                column: "Cpf",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Candidates_Email",
                table: "Candidates",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Candidates_JobId",
                table: "Candidates",
                column: "JobId");

            migrationBuilder.CreateIndex(
                name: "IX_Candidates_RecruiterId",
                table: "Candidates",
                column: "RecruiterId");

            migrationBuilder.CreateIndex(
                name: "IX_CandidateTags_TagsId",
                table: "CandidateTags",
                column: "TagsId");

            migrationBuilder.CreateIndex(
                name: "IX_Evaluations_CandidateId",
                table: "Evaluations",
                column: "CandidateId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_JobApplications_CandidateId",
                table: "JobApplications",
                column: "CandidateId");

            migrationBuilder.CreateIndex(
                name: "IX_JobApplications_JobId",
                table: "JobApplications",
                column: "JobId");

            migrationBuilder.CreateIndex(
                name: "IX_JobTags_JobId",
                table: "JobTags",
                column: "JobId");

            migrationBuilder.CreateIndex(
                name: "IX_PortugueseReadingTexts_Difficulty_IsActive",
                table: "PortugueseReadingTexts",
                columns: new[] { "DifficultyLevel", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_QuestionAnswers_UpdatedByRecruiterId",
                table: "QuestionAnswers",
                column: "UpdatedByRecruiterId");

            migrationBuilder.CreateIndex(
                name: "IX_QuestionTemplates_CategoryTags",
                table: "QuestionTemplates",
                column: "CategoryTags");

            migrationBuilder.CreateIndex(
                name: "IX_QuestionTemplates_CreatedByRecruiterId",
                table: "QuestionTemplates",
                column: "CreatedByRecruiterId");

            migrationBuilder.CreateIndex(
                name: "IX_QuestionTemplates_DifficultyLevel",
                table: "QuestionTemplates",
                column: "DifficultyLevel");

            migrationBuilder.CreateIndex(
                name: "IX_QuestionTemplates_GroupId_Order",
                table: "QuestionTemplates",
                columns: new[] { "TestQuestionGroupId", "GroupOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_QuestionTemplates_TestType_IsActive",
                table: "QuestionTemplates",
                columns: new[] { "TestType", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_Recruiters_Email",
                table: "Recruiters",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tags_Name",
                table: "Tags",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TestInstances_CandidateId",
                table: "TestInstances",
                column: "CandidateId");

            migrationBuilder.CreateIndex(
                name: "IX_TestInstances_CreatedAt",
                table: "TestInstances",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_TestInstances_PortugueseReadingTextId",
                table: "TestInstances",
                column: "PortugueseReadingTextId");

            migrationBuilder.CreateIndex(
                name: "IX_TestInstances_PortugueseReadingTextId1",
                table: "TestInstances",
                column: "PortugueseReadingTextId1");

            migrationBuilder.CreateIndex(
                name: "IX_TestInstances_Status",
                table: "TestInstances",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_TestInstances_TestType",
                table: "TestInstances",
                column: "TestType");

            migrationBuilder.CreateIndex(
                name: "UX_TestInstances_Candidate_TestType",
                table: "TestInstances",
                columns: new[] { "CandidateId", "TestType" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TestQuestionGroups_IsActive",
                table: "TestQuestionGroups",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_TestQuestionGroups_TestType",
                table: "TestQuestionGroups",
                column: "TestType");

            migrationBuilder.CreateIndex(
                name: "UX_TestQuestionGroups_TestType_Active",
                table: "TestQuestionGroups",
                columns: new[] { "TestType", "IsActive" },
                unique: true,
                filter: "\"IsActive\" = true");

            migrationBuilder.CreateIndex(
                name: "IX_TestQuestionResponses_CandidateId",
                table: "TestQuestionResponses",
                column: "CandidateId");

            migrationBuilder.CreateIndex(
                name: "IX_TestQuestionResponses_QuestionSnapshotId",
                table: "TestQuestionResponses",
                column: "QuestionSnapshotId");

            migrationBuilder.CreateIndex(
                name: "IX_TestQuestionResponses_TestInstanceId",
                table: "TestQuestionResponses",
                column: "TestInstanceId");

            migrationBuilder.CreateIndex(
                name: "UX_TestQuestionResponses_Test_Question",
                table: "TestQuestionResponses",
                columns: new[] { "TestInstanceId", "QuestionSnapshotId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TestQuestionSnapshots_QuestionTemplateId",
                table: "TestQuestionSnapshots",
                column: "QuestionTemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_TestQuestionSnapshots_TestInstanceId",
                table: "TestQuestionSnapshots",
                column: "TestInstanceId");

            migrationBuilder.CreateIndex(
                name: "UX_TestQuestionSnapshots_Test_Order",
                table: "TestQuestionSnapshots",
                columns: new[] { "TestInstanceId", "QuestionOrder" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TestVideoResponses_CandidateId",
                table: "TestVideoResponses",
                column: "CandidateId");

            migrationBuilder.CreateIndex(
                name: "IX_TestVideoResponses_QuestionSnapshotId",
                table: "TestVideoResponses",
                column: "QuestionSnapshotId");

            migrationBuilder.CreateIndex(
                name: "IX_TestVideoResponses_TestInstanceId",
                table: "TestVideoResponses",
                column: "TestInstanceId");

            migrationBuilder.CreateIndex(
                name: "IX_TestVideoResponses_UploadedAt",
                table: "TestVideoResponses",
                column: "UploadedAt");

            migrationBuilder.CreateIndex(
                name: "UX_TestVideoResponses_Test_QuestionNumber",
                table: "TestVideoResponses",
                columns: new[] { "TestInstanceId", "QuestionNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VisualRetentionPatterns_Difficulty_IsActive",
                table: "VisualRetentionPatterns",
                columns: new[] { "DifficultyLevel", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_VisualRetentionSelections_CorrectPatternId",
                table: "VisualRetentionSelections",
                column: "CorrectPatternId");

            migrationBuilder.CreateIndex(
                name: "IX_VisualRetentionSelections_SelectedPatternId",
                table: "VisualRetentionSelections",
                column: "SelectedPatternId");

            migrationBuilder.CreateIndex(
                name: "IX_VisualRetentionSelections_TestInstanceId",
                table: "VisualRetentionSelections",
                column: "TestInstanceId");

            migrationBuilder.CreateIndex(
                name: "UX_VisualRetentionSelections_Test_Sequence",
                table: "VisualRetentionSelections",
                columns: new[] { "TestInstanceId", "PatternSequenceNumber" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CandidateAuthTokens");

            migrationBuilder.DropTable(
                name: "CandidateConsents");

            migrationBuilder.DropTable(
                name: "CandidateTags");

            migrationBuilder.DropTable(
                name: "Evaluations");

            migrationBuilder.DropTable(
                name: "JobApplications");

            migrationBuilder.DropTable(
                name: "JobTags");

            migrationBuilder.DropTable(
                name: "QuestionAnswers");

            migrationBuilder.DropTable(
                name: "TestQuestionResponses");

            migrationBuilder.DropTable(
                name: "TestVideoResponses");

            migrationBuilder.DropTable(
                name: "VisualRetentionSelections");

            migrationBuilder.DropTable(
                name: "Tags");

            migrationBuilder.DropTable(
                name: "TestQuestionSnapshots");

            migrationBuilder.DropTable(
                name: "VisualRetentionPatterns");

            migrationBuilder.DropTable(
                name: "QuestionTemplates");

            migrationBuilder.DropTable(
                name: "TestInstances");

            migrationBuilder.DropTable(
                name: "TestQuestionGroups");

            migrationBuilder.DropTable(
                name: "Candidates");

            migrationBuilder.DropTable(
                name: "PortugueseReadingTexts");

            migrationBuilder.DropTable(
                name: "Jobs");

            migrationBuilder.DropTable(
                name: "Recruiters");
        }
    }
}
