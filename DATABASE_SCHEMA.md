# Dignus Database Schema Documentation

Complete database schema documentation for the Dignus candidate assessment platform.

**Generated from migration:** `20251022113547_InitialCreate.cs`  
**Database:** PostgreSQL with Entity Framework Core 9.0  
**Total Tables:** 16  
**Last updated:** October 22, 2025

## 📋 Table Summary

| Category | Tables | Purpose |
|----------|--------|---------|
| **Authentication & Security** | 2 | Token-based auth, LGPD compliance |
| **Core Business** | 5 | Jobs, candidates, recruiters, applications |
| **Test System** | 6 | Questions, tests, responses, scoring |
| **Content & Media** | 3 | Reading texts, visual patterns, selections |

---

## 🔐 Authentication & Security

### CandidateAuthTokens
**Purpose**: Secure CPF + Email dual-factor authentication with brute-force protection.

| Field | Type | Constraints | Description |
|-------|------|-------------|-------------|
| `Id` | uuid | PK | Primary key identifier |
| `CPF` | varchar(11) | NOT NULL, Max 11 | Brazilian tax ID number |
| `Email` | varchar(255) | NOT NULL, Max 255 | Candidate email address |
| `TokenCode` | varchar(6) | NOT NULL, Max 6 | 6-digit authentication code |
| `ExpiresAt` | timestamptz | NOT NULL | Token expiration time |
| `IsUsed` | boolean | NOT NULL | Whether token has been consumed |
| `FailedAttempts` | integer | NOT NULL | Failed authentication attempts |
| `LockedUntil` | timestamptz | NULL | Account lockout expiration |
| `CreatedAt` | timestamptz | NOT NULL | Token generation time |
| `UsedAt` | timestamptz | NULL | Token consumption time |
| `IpAddress` | varchar(45) | NULL, Max 45 | Request IP address |
| `UserAgent` | varchar(500) | NULL, Max 500 | Browser information |

**Indexes**: `CPF`, `CPF+IsUsed`

### CandidateConsents
**Purpose**: LGPD compliance with comprehensive consent tracking and audit trail.

| Field | Type | Constraints | Description |
|-------|------|-------------|-------------|
| `Id` | uuid | PK | Primary key identifier |
| `CandidateId` | uuid | FK → Candidates | Candidate reference |
| `CPF` | varchar(11) | NOT NULL, Max 11 | CPF for audit trail |
| `AcceptedPrivacyPolicy` | boolean | NOT NULL | Privacy policy consent |
| `PrivacyPolicyAcceptedAt` | timestamptz | NULL | Privacy consent timestamp |
| `PrivacyPolicyVersion` | varchar(20) | NULL, Max 20 | Policy version accepted |
| `AcceptedDataSharing` | boolean | NOT NULL | Data sharing consent |
| `DataSharingAcceptedAt` | timestamptz | NULL | Data consent timestamp |
| `AcceptedCreditAnalysis` | boolean | NOT NULL | Credit analysis consent |
| `CreditAnalysisAcceptedAt` | timestamptz | NULL | Credit consent timestamp |
| `IpAddress` | varchar(45) | NULL, Max 45 | Consent IP address |
| `UserAgent` | varchar(500) | NULL, Max 500 | Consent browser info |
| `CreatedAt` | timestamptz | NOT NULL | Record creation time |

**Indexes**: `CandidateId`, `CPF`  
**Foreign Keys**: `CandidateId` → `Candidates.Id` (CASCADE)

---

## 👥 Core Business Entities

### Jobs
**Purpose**: Job posting management with comprehensive metadata and lifecycle tracking.

| Field | Type | Constraints | Description |
|-------|------|-------------|-------------|
| `Id` | uuid | PK | Primary key identifier |
| `Name` | varchar(200) | NOT NULL, Max 200 | Job title/position name |
| `Description` | text | NULL | Detailed job description |
| `Requirements` | text | NULL | Job requirements |
| `Location` | varchar(500) | NULL, Max 500 | Job location |
| `Company` | varchar(200) | NULL, Max 200 | Company name |
| `Status` | varchar(50) | NOT NULL, Max 50 | Job status (Active/Inactive) |
| `PublishedAt` | timestamptz | NULL | Publication date |
| `ExpiresAt` | timestamptz | NULL | Expiration date |
| `Owner` | varchar(200) | NULL, Max 200 | Job owner identifier |
| `CreatedAt` | timestamptz | NOT NULL | Creation timestamp |
| `UpdatedAt` | timestamptz | NOT NULL | Last update timestamp |

### Candidates
**Purpose**: Central candidate management with comprehensive profile data and status tracking.

| Field | Type | Constraints | Description |
|-------|------|-------------|-------------|
| `Id` | uuid | PK | Primary key identifier |
| `Name` | text | NOT NULL | Candidate full name |
| `Cpf` | varchar(11) | NOT NULL, UNIQUE, Max 11 | Brazilian tax ID |
| `Email` | text | NOT NULL, UNIQUE | Email address |
| `Phone` | text | NULL | Phone number |
| `BirthDate` | timestamptz | NOT NULL | Date of birth |
| `Status` | integer | NOT NULL | Candidate status enum |
| `CreatedAt` | timestamptz | NOT NULL | Registration timestamp |
| `JobId` | uuid | FK → Jobs, NOT NULL | Associated job |
| `RecruiterId` | uuid | FK → Recruiters, NOT NULL | Assigned recruiter |
| `GupyId` | text | NULL | External Gupy system ID |
| `GupyLastSync` | timestamptz | NULL | Last Gupy sync time |
| `HasAcceptedLGPD` | boolean | NOT NULL | LGPD acceptance flag |
| `LGPDAcceptedAt` | timestamptz | NULL | LGPD acceptance time |
| `IsActive` | boolean | NOT NULL | Active status flag |

**Indexes**: `Cpf` (unique), `Email` (unique), `JobId`, `RecruiterId`  
**Foreign Keys**: 
- `JobId` → `Jobs.Id` (RESTRICT)
- `RecruiterId` → `Recruiters.Id` (SET NULL)

### Recruiters
**Purpose**: System user management for recruiters who manage candidates and assessments.

| Field | Type | Constraints | Description |
|-------|------|-------------|-------------|
| `Id` | uuid | PK | Primary key identifier |
| `Name` | text | NOT NULL | Recruiter full name |
| `Email` | text | NOT NULL, UNIQUE | Email address |
| `CreatedAt` | timestamptz | NOT NULL | Account creation time |

**Indexes**: `Email` (unique)

### JobApplications
**Purpose**: Candidate job applications with status tracking and document management.

| Field | Type | Constraints | Description |
|-------|------|-------------|-------------|
| `Id` | uuid | PK | Primary key identifier |
| `JobId` | uuid | FK → Jobs, NOT NULL | Job reference |
| `CandidateId` | uuid | FK → Candidates, NOT NULL | Candidate reference |
| `CoverLetter` | text | NULL | Cover letter text |
| `AdditionalDocuments` | text | NULL | Additional documents |
| `Status` | varchar(50) | NOT NULL, Max 50 | Application status |
| `AppliedAt` | timestamptz | NOT NULL | Application timestamp |
| `UpdatedAt` | timestamptz | NOT NULL | Last update timestamp |

**Indexes**: `JobId`, `CandidateId`  
**Foreign Keys**: 
- `JobId` → `Jobs.Id` (CASCADE)
- `CandidateId` → `Candidates.Id` (RESTRICT)

### Evaluations
**Purpose**: Comprehensive evaluation results storage across all assessment types.

| Field | Type | Constraints | Description |
|-------|------|-------------|-------------|
| `Id` | uuid | PK | Primary key identifier |
| `PortugueseTestFeedback` | integer | NULL | Portuguese test score |
| `MathTestFeedback` | text | NULL | Math test feedback |
| `VideoInterviewFeedback` | text | NULL | Video interview assessment |
| `PsychologyTestFeedback` | text | NULL | Psychology evaluation |
| `EvaluatedAt` | timestamptz | NOT NULL | Evaluation timestamp |
| `CandidateId` | uuid | FK → Candidates, NOT NULL, UNIQUE | Candidate reference |

**Indexes**: `CandidateId` (unique - one evaluation per candidate)  
**Foreign Keys**: `CandidateId` → `Candidates.Id` (CASCADE)

---

## 🧪 Test System Architecture

### TestQuestionGroups
**Purpose**: Question organization by test type with business rule enforcement for active groups.

| Field | Type | Constraints | Description |
|-------|------|-------------|-------------|
| `Id` | uuid | PK, DEFAULT gen_random_uuid() | Primary key identifier |
| `TestType` | integer | NOT NULL, CHECK (1-5) | Test type (Portuguese=1, Math=2, Interview=3, Psychology=4, Visual=5) |
| `GroupName` | varchar(200) | NOT NULL, Max 200 | Group name |
| `Description` | varchar(1000) | NULL, Max 1000 | Group description |
| `DifficultyLevel` | varchar(20) | NULL, Max 20 | Difficulty level |
| `IsActive` | boolean | NOT NULL, DEFAULT true | Active status |
| `CreatedAt` | timestamptz | NOT NULL, DEFAULT NOW() | Creation time |
| `UpdatedAt` | timestamptz | NULL | Last update time |
| `CreatedByRecruiterId` | uuid | FK → Recruiters, NULL | Creator reference |

**Indexes**: `TestType`, `IsActive`, `TestType+IsActive` (unique with filter)  
**Business Rule**: Only ONE active group per test type  
**Check Constraints**: `TestType` ∈ {1,2,3,4,5}

### QuestionTemplates
**Purpose**: Individual questions with rich metadata, versioning, and flexible answer structures.

| Field | Type | Constraints | Description |
|-------|------|-------------|-------------|
| `Id` | uuid | PK, DEFAULT gen_random_uuid() | Primary key identifier |
| `TestType` | integer | NOT NULL | Test type enum |
| `QuestionText` | text | NOT NULL | Question content |
| `OptionsJson` | jsonb | NULL | Multiple choice options |
| `AllowMultipleAnswers` | boolean | NOT NULL | Multiple answers flag |
| `MaxAnswersAllowed` | integer | NULL | Max answer limit |
| `DifficultyLevel` | varchar(20) | NOT NULL, DEFAULT 'medium' | Difficulty level |
| `CategoryTags` | text[] | NULL | Category tags array |
| `EstimatedTimeSeconds` | integer | NULL | Expected time |
| `PointValue` | decimal(4,2) | NOT NULL, DEFAULT 1.00 | Point value |
| `IsActive` | boolean | NOT NULL | Active status |
| `Version` | integer | NOT NULL, DEFAULT 1 | Version number |
| `CreatedAt` | timestamptz | NOT NULL, DEFAULT NOW() | Creation time |
| `UpdatedAt` | timestamptz | NULL | Update time |
| `CreatedByRecruiterId` | uuid | FK → Recruiters, NULL | Creator reference |
| `TestQuestionGroupId` | uuid | FK → TestQuestionGroups, NULL | Group reference |
| `GroupOrder` | integer | NULL | Order within group |

**Indexes**: `TestType+IsActive`, `CategoryTags` (GIN), `DifficultyLevel`, `GroupId+Order`, `CreatedByRecruiterId`

### QuestionAnswers
**Purpose**: Correct answers and grading criteria with variation support.

| Field | Type | Constraints | Description |
|-------|------|-------------|-------------|
| `QuestionTemplateId` | uuid | PK, FK → QuestionTemplates | Question reference |
| `CorrectAnswer` | text | NULL | Correct answer text |
| `ExpectedAnswerGuideJson` | jsonb | NULL | Grading guide |
| `GradingNotesMarkdown` | text | NULL | Grading notes |
| `AcceptableVariationsJson` | jsonb | NULL | Answer variations |
| `UpdatedAt` | timestamptz | NOT NULL, DEFAULT NOW() | Update time |
| `UpdatedByRecruiterId` | uuid | FK → Recruiters, NULL | Updater reference |

**Indexes**: `UpdatedByRecruiterId`  
**Foreign Keys**: 
- `QuestionTemplateId` → `QuestionTemplates.Id` (CASCADE)
- `UpdatedByRecruiterId` → `Recruiters.Id` (SET NULL)

### TestInstances
**Purpose**: Individual test sessions with comprehensive progress and performance tracking.

| Field | Type | Constraints | Description |
|-------|------|-------------|-------------|
| `Id` | uuid | PK, DEFAULT gen_random_uuid() | Primary key identifier |
| `TestType` | integer | NOT NULL, CHECK (1-5) | Test type |
| `CandidateId` | uuid | FK → Candidates, NOT NULL | Candidate reference |
| `Status` | integer | NOT NULL, DEFAULT 1 | Test status enum |
| `Score` | decimal(5,2) | NULL | Final score |
| `RawScore` | decimal(5,2) | NULL | Raw score |
| `MaxPossibleScore` | decimal(5,2) | NULL | Maximum score |
| `StartedAt` | timestamptz | NULL | Start time |
| `CompletedAt` | timestamptz | NULL | Completion time |
| `DurationSeconds` | integer | NULL | Actual duration |
| `TimeLimitSeconds` | integer | NULL | Time limit |
| `TestConfigVersion` | integer | NOT NULL, DEFAULT 1 | Config version |
| `CreatedAt` | timestamptz | NOT NULL, DEFAULT NOW() | Creation time |
| `MetadataJson` | jsonb | NULL | Additional metadata |
| `PortugueseReadingTextId` | uuid | FK → PortugueseReadingTexts, NULL | Reading text reference |
| `PortugueseReadingTextVersion` | integer | NULL | Reading text version |

**Indexes**: `CandidateId`, `TestType`, `Status`, `CreatedAt`, `CandidateId+TestType` (unique)  
**Business Rule**: One test per candidate per test type  
**Check Constraints**: `TestType` ∈ {1,2,3,4,5}

### TestQuestionSnapshots
**Purpose**: Immutable audit trail of question state at test time for compliance and replay.

| Field | Type | Constraints | Description |
|-------|------|-------------|-------------|
| `Id` | uuid | PK, DEFAULT gen_random_uuid() | Primary key identifier |
| `TestInstanceId` | uuid | FK → TestInstances, NOT NULL | Test reference |
| `QuestionTemplateId` | uuid | FK → QuestionTemplates, NULL | Original question reference |
| `QuestionTemplateVersion` | integer | NOT NULL | Question version |
| `QuestionText` | text | NOT NULL | Question text snapshot |
| `OptionsJson` | jsonb | NULL | Options snapshot |
| `AllowMultipleAnswers` | boolean | NOT NULL | Multiple answers snapshot |
| `MaxAnswersAllowed` | integer | NULL | Max answers snapshot |
| `QuestionOrder` | integer | NOT NULL | Question order |
| `PointValue` | decimal(4,2) | NOT NULL | Point value snapshot |
| `EstimatedTimeSeconds` | integer | NULL | Time estimate snapshot |
| `CorrectAnswerSnapshot` | text | NULL | Correct answer snapshot |
| `ExpectedAnswerGuideSnapshot` | jsonb | NULL | Grading guide snapshot |

**Indexes**: `TestInstanceId`, `QuestionTemplateId`, `TestInstanceId+QuestionOrder` (unique)

### TestQuestionResponses
**Purpose**: Multiple-choice question responses with detailed analytics and scoring.

| Field | Type | Constraints | Description |
|-------|------|-------------|-------------|
| `Id` | uuid | PK, DEFAULT gen_random_uuid() | Primary key identifier |
| `TestInstanceId` | uuid | FK → TestInstances, NOT NULL | Test reference |
| `QuestionSnapshotId` | uuid | FK → TestQuestionSnapshots, NOT NULL | Question snapshot reference |
| `SelectedAnswersJson` | jsonb | NOT NULL | Selected answers |
| `ResponseTimeMs` | integer | NULL | Response time |
| `AnsweredAt` | timestamptz | NOT NULL, DEFAULT NOW() | Answer timestamp |
| `IsCorrect` | boolean | NULL | Correctness flag |
| `PointsEarned` | decimal(4,2) | NULL | Points earned |
| `CandidateId` | uuid | FK → Candidates, NOT NULL | Candidate reference |

**Indexes**: `TestInstanceId`, `QuestionSnapshotId`, `CandidateId`, `TestInstanceId+QuestionSnapshotId` (unique)

### TestVideoResponses
**Purpose**: Video responses for interview questions with AI analysis integration.

| Field | Type | Constraints | Description |
|-------|------|-------------|-------------|
| `Id` | uuid | PK, DEFAULT gen_random_uuid() | Primary key identifier |
| `TestInstanceId` | uuid | FK → TestInstances, NOT NULL | Test reference |
| `QuestionSnapshotId` | uuid | FK → TestQuestionSnapshots, NULL | Question snapshot reference |
| `QuestionNumber` | integer | NOT NULL | Question sequence number |
| `ResponseType` | integer | NULL, CHECK (NULL OR 1,2) | Response type |
| `BlobUrl` | varchar(1000) | NOT NULL, Max 1000 | Video storage URL |
| `BlobContainerPath` | varchar(500) | NULL, Max 500 | Storage path |
| `FileSizeBytes` | bigint | NOT NULL | File size |
| `UploadedAt` | timestamptz | NOT NULL, DEFAULT NOW() | Upload time |
| `CandidateId` | uuid | FK → Candidates, NOT NULL | Candidate reference |
| `Score` | varchar(50) | NULL, Max 50 | AI-generated score |
| `Feedback` | text | NULL | AI feedback |
| `Verdict` | varchar(50) | NULL, Max 50 | AI verdict |
| `AnalyzedAt` | timestamptz | NULL | AI analysis time |

**Indexes**: `TestInstanceId`, `CandidateId`, `QuestionSnapshotId`, `UploadedAt`, `TestInstanceId+QuestionNumber` (unique)  
**Check Constraints**: `ResponseType` ∈ {NULL, 1, 2}

---

## 📚 Content & Media Management

### PortugueseReadingTexts
**Purpose**: Reading passages for Portuguese comprehension tests with difficulty management.

| Field | Type | Constraints | Description |
|-------|------|-------------|-------------|
| `Id` | uuid | PK, DEFAULT gen_random_uuid() | Primary key identifier |
| `Title` | varchar(200) | NOT NULL, Max 200 | Passage title |
| `Content` | text | NOT NULL | Reading content |
| `AuthorName` | varchar(200) | NULL, Max 200 | Author name |
| `SourceAttribution` | text | NULL | Source citation |
| `DifficultyLevel` | varchar(20) | NOT NULL, DEFAULT 'medium', Max 20 | Difficulty level |
| `EstimatedReadingTimeMinutes` | integer | NOT NULL, DEFAULT 3 | Reading time estimate |
| `WordCount` | integer | NULL | Word count |
| `IsActive` | boolean | NOT NULL, DEFAULT true | Active status |
| `Version` | integer | NOT NULL, DEFAULT 1 | Version number |
| `CreatedAt` | timestamptz | NOT NULL, DEFAULT NOW() | Creation time |
| `UpdatedAt` | timestamptz | NULL | Update time |

**Indexes**: `DifficultyLevel+IsActive`

### VisualRetentionPatterns
**Purpose**: Pattern images for visual memory retention tests with difficulty scaling.

| Field | Type | Constraints | Description |
|-------|------|-------------|-------------|
| `Id` | uuid | PK, DEFAULT gen_random_uuid() | Primary key identifier |
| `PatternImageUrl` | varchar(1000) | NOT NULL, Max 1000 | Pattern image URL |
| `DifficultyLevel` | integer | NOT NULL, CHECK (1-5) | Difficulty level (1-5) |
| `SequenceOrder` | integer | NOT NULL | Pattern sequence order |
| `DurationMs` | integer | NOT NULL | Display duration |
| `IsActive` | boolean | NOT NULL, DEFAULT true | Active status |
| `CreatedAt` | timestamptz | NOT NULL, DEFAULT NOW() | Creation time |

**Indexes**: `DifficultyLevel+IsActive`  
**Check Constraints**: `DifficultyLevel` ∈ {1,2,3,4,5}

### VisualRetentionSelections
**Purpose**: Candidate pattern selections in visual retention tests with performance tracking.

| Field | Type | Constraints | Description |
|-------|------|-------------|-------------|
| `Id` | uuid | PK, DEFAULT gen_random_uuid() | Primary key identifier |
| `TestInstanceId` | uuid | FK → TestInstances, NOT NULL | Test reference |
| `PatternSequenceNumber` | integer | NOT NULL | Sequence number |
| `SelectedPatternId` | uuid | FK → VisualRetentionPatterns, NULL | Selected pattern |
| `CorrectPatternId` | uuid | FK → VisualRetentionPatterns, NOT NULL | Correct pattern |
| `IsCorrect` | boolean | NOT NULL | Correctness flag |
| `ResponseTimeMs` | integer | NULL | Response time |
| `AnsweredAt` | timestamptz | NOT NULL, DEFAULT NOW() | Answer timestamp |

**Indexes**: `TestInstanceId`, `SelectedPatternId`, `CorrectPatternId`, `TestInstanceId+PatternSequenceNumber` (unique)

---

## 🏷️ Relationships & Tagging

### Tags
**Purpose**: Generic tagging system for categorization with UI display properties.

| Field | Type | Constraints | Description |
|-------|------|-------------|-------------|
| `Id` | uuid | PK | Primary key identifier |
| `Name` | varchar(100) | NOT NULL, UNIQUE, Max 100 | Tag name |
| `Color` | varchar(7) | NULL, Max 7 | Hex color code |
| `Icon` | varchar(50) | NULL, Max 50 | Icon identifier |

**Indexes**: `Name` (unique)

### JobTags
**Purpose**: Job categorization with visual styling for filtering and organization.

| Field | Type | Constraints | Description |
|-------|------|-------------|-------------|
| `Id` | uuid | PK | Primary key identifier |
| `JobId` | uuid | FK → Jobs, NOT NULL | Job reference |
| `Label` | varchar(100) | NOT NULL, Max 100 | Tag label |
| `Tone` | varchar(20) | NOT NULL, Max 20 | Visual tone |
| `CreatedAt` | timestamptz | NOT NULL | Creation time |

**Indexes**: `JobId`  
**Foreign Keys**: `JobId` → `Jobs.Id` (CASCADE)

### CandidateTags
**Purpose**: Many-to-many relationship linking candidates to tags for categorization.

| Field | Type | Constraints | Description |
|-------|------|-------------|-------------|
| `CandidatesId` | uuid | PK, FK → Candidates | Candidate reference |
| `TagsId` | uuid | PK, FK → Tags | Tag reference |

**Composite Primary Key**: (`CandidatesId`, `TagsId`)  
**Indexes**: `TagsId`  
**Foreign Keys**: 
- `CandidatesId` → `Candidates.Id` (CASCADE)
- `TagsId` → `Tags.Id` (CASCADE)

---

## 🔒 Database Constraints & Business Rules

### Unique Constraints
- **Candidates**: One candidate per CPF, one per email
- **Recruiters**: One recruiter per email
- **Tags**: Unique tag names
- **TestInstances**: One test per candidate per test type
- **TestQuestionGroups**: One active group per test type (with filter)
- **TestQuestionSnapshots**: Unique question order per test
- **TestQuestionResponses**: One response per question per test
- **TestVideoResponses**: One video per question number per test
- **VisualRetentionSelections**: One selection per sequence per test

### Check Constraints
- **TestQuestionGroups.TestType**: Values must be 1, 2, 3, 4, or 5
- **TestInstances.TestType**: Values must be 1, 2, 3, 4, or 5
- **VisualRetentionPatterns.DifficultyLevel**: Values must be between 1 and 5
- **TestVideoResponses.ResponseType**: Values must be NULL, 1, or 2

### Foreign Key Relationships
- **CASCADE**: Delete parent removes children (consent records, applications, test data)
- **RESTRICT**: Prevent deletion if children exist (job-candidate assignments)
- **SET NULL**: Set reference to NULL on parent deletion (recruiter assignments)

### Default Values & Auto-Generation
- **UUID Generation**: Most tables use `gen_random_uuid()` for primary keys
- **Timestamps**: `NOW()` for creation timestamps
- **Booleans**: `true` for IsActive flags
- **Integers**: `1` for versions and default statuses
- **Strings**: `'medium'` for difficulty levels

### Performance Optimizations
- **Compound Indexes**: Multi-column indexes for common query patterns
- **Filtered Indexes**: Unique constraints with WHERE clauses for business rules
- **GIN Indexes**: Full-text search support for tag arrays
- **Foreign Key Indexes**: Automatic indexing for all foreign key columns

This schema supports a complete candidate assessment platform with robust data integrity, security compliance (LGPD), comprehensive audit capabilities, and high-performance query optimization.