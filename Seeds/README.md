# 📊 Database Seed Scripts

This folder contains SQL scripts to populate the database with initial test data for the unified schema.

## 🎯 Available Seed Scripts

### `SeedQuestionTemplates.sql`
Seeds question templates and answers for all test types in the unified schema.

**Contents:**
- **Portuguese**: 3 sample questions (grammar, vocabulary, reading comprehension)
- **Math**: 10 questions (arithmetic, algebra, geometry, word problems)
- **Psychology**: 20 personality assessment questions
- **Visual Retention**: 15 memory/pattern recognition questions

**Total**: 48 questions with corresponding answers in `QuestionAnswers` table

## 🚀 How to Run

### Option 1: Using psql (Recommended)

```bash
# Connect to your PostgreSQL database
psql -h localhost -U postgres -d Dignus

# Run the seed script
\i 'C:/Users/15555/workspaces/bemol-workspace/Dignus/Dignus.Data/Seeds/SeedQuestionTemplates.sql'
```

### Option 2: Using pgAdmin
1. Open pgAdmin and connect to your database
2. Right-click on your database → Query Tool
3. Open the `SeedQuestionTemplates.sql` file
4. Click Execute (F5)

### Option 3: Using DBeaver or Another SQL Client
1. Connect to the Dignus database
2. Open SQL Editor
3. Load and execute `SeedQuestionTemplates.sql`

### Option 4: Using dotnet ef with Custom Migration

```bash
cd Dignus.Data
# Create a new migration that runs the seed script
dotnet ef migrations add SeedQuestionTemplates --context DignusContextNew

# Then manually edit the migration to execute the SQL
# Edit: Migrations/[timestamp]_SeedQuestionTemplates.cs
# Add: migrationBuilder.Sql(File.ReadAllText("Seeds/SeedQuestionTemplates.sql"));

# Apply migration
dotnet ef database update --context DignusContextNew
```

## ✅ Verification

After running the seed script, verify the data was inserted:

```sql
-- Check question counts by test type
SELECT
    "TestType",
    CASE
        WHEN "TestType" = 1 THEN 'Portuguese'
        WHEN "TestType" = 2 THEN 'Math'
        WHEN "TestType" = 3 THEN 'Psychology'
        WHEN "TestType" = 4 THEN 'Visual Retention'
    END as "TestName",
    COUNT(*) as "QuestionCount"
FROM "QuestionTemplates"
GROUP BY "TestType"
ORDER BY "TestType";

-- Expected output:
-- TestType | TestName          | QuestionCount
-- ---------|-------------------|---------------
-- 1        | Portuguese        | 3
-- 2        | Math              | 10
-- 3        | Psychology        | 20
-- 4        | Visual Retention  | 15

-- Verify all questions have answers
SELECT
    qt."TestType",
    COUNT(qt."Id") as "TotalQuestions",
    COUNT(qa."QuestionTemplateId") as "QuestionsWithAnswers"
FROM "QuestionTemplates" qt
LEFT JOIN "QuestionAnswers" qa ON qt."Id" = qa."QuestionTemplateId"
GROUP BY qt."TestType"
ORDER BY qt."TestType";
```

## 🔄 Re-running the Script

The script is idempotent and can be run multiple times. If you want to reset the data:

```sql
-- Clean up existing data
DELETE FROM "QuestionAnswers";
DELETE FROM "QuestionTemplates";

-- Then re-run the seed script
```

##⚠️ Notes

- **Psychology Questions**: These have `NULL` for `CorrectAnswer` since they're personality assessments without right/wrong answers
- **Visual Retention Questions**: The answers are placeholders - in production, these would be dynamically generated based on actual patterns shown
- **Question IDs**: Generated using `gen_random_uuid()` - will be different each time you run the script
- **TestType Enum Values**:
  - `1` = Portuguese
  - `2` = Math
  - `3` = Psychology
  - `4` = Visual Retention
  - `5` = Interview (not included in seeds - video-based)

## 📝 Adding More Questions

To add more questions, follow the pattern in the script:

```sql
-- Insert question
INSERT INTO "QuestionTemplates" (...)
VALUES (gen_random_uuid(), test_type, question_text, ...);

-- Insert answer
DO $$
DECLARE v_question_id UUID;
BEGIN
    SELECT "Id" INTO v_question_id
    FROM "QuestionTemplates"
    WHERE "QuestionText" = 'your question text'
    LIMIT 1;

    INSERT INTO "QuestionAnswers" (...)
    VALUES (v_question_id, correct_answer, ...);
END $$;
```

## 🔗 Related Files

- **Schema Definition**: `Dignus.Data/DignusContextNew.cs`
- **Entity Models**: `Dignus.Data/Models/Core/QuestionTemplate.cs`, `QuestionAnswer.cs`
- **Test Service**: `Dignus.Candidate.Back/Services/TestService.cs`
