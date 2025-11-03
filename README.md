# Dignus.Data - Integration Guide

This guide provides step-by-step instructions to integrate the Dignus.Data library into your .NET API project.

## Prerequisites

- .NET 9.0 or later
- PostgreSQL database
- Visual Studio or .NET CLI

## Installation

### 1. Add Project Reference

Add the Dignus.Data project to your API solution:

```bash
# If using .NET CLI
dotnet add reference path/to/Dignus.Data/Dignus.Data.csproj

# Or add to your .csproj file
<ProjectReference Include="path\to\Dignus.Data\Dignus.Data.csproj" />
```

### 2. Install Required NuGet Packages

If not already installed in your API project, add these packages:

```bash
dotnet add package Microsoft.EntityFrameworkCore
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL
dotnet add package Microsoft.EntityFrameworkCore.Tools
dotnet add package Microsoft.Extensions.Configuration.Json
```

## Configuration

### 1. Connection String

Add your PostgreSQL connection string to `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=dignus_db;Username=your_user;Password=your_password"
  }
}
```

### 2. Dependency Injection Setup

In your `Program.cs` or `Startup.cs`, configure the DbContext:

```csharp
using Dignus.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add DbContext
builder.Services.AddDbContext<DignusContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add repositories (Unit of Work pattern)
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<ICandidateRepository, CandidateRepository>();
builder.Services.AddScoped<IRecruiterRepository, RecruiterRepository>();
builder.Services.AddScoped<IEvaluationRepository, EvaluationRepository>();
builder.Services.AddScoped<IQuestionRepository, QuestionRepository>();
builder.Services.AddScoped<IPortugueseTestRepository, PortugueseTestRepository>();
builder.Services.AddScoped<IMathTestRepository, MathTestRepository>();
builder.Services.AddScoped<IPsychologyTestRepository, PsychologyTestRepository>();
builder.Services.AddScoped<IAudioSubmissionRepository, AudioSubmissionRepository>();
builder.Services.AddScoped<IVideoSubmissionRepository, VideoSubmissionRepository>();

var app = builder.Build();
```

### 3. Add Using Statements

Add these using statements to your controller files:

```csharp
using Dignus.Data;
using Dignus.Data.Models;
using Dignus.Data.Repositories.Interfaces;
```

## Database Migration

Run migrations to create the database schema:

```bash
# Update database with existing migrations
dotnet ef database update --project Dignus.Data

# Or if running from your API project directory
dotnet ef database update --project path/to/Dignus.Data
```

## Automatic Database Migration

To ensure your database schema is always up to date, you can configure your API to apply pending migrations automatically at startup. This is useful for development and small-scale deployments.

### 1. Add Migration Execution to Program.cs

After building your app in `Program.cs`, add the following code before `app.Run();`:

```csharp
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<Dignus.Data.DignusContext>();
    db.Database.Migrate();
}
```

This code creates a service scope, retrieves the `DignusContext` from the dependency injection container, and applies any pending migrations to the database automatically.

### 2. Notes

- Make sure `DignusContext` is registered in your DI container as shown in the configuration section.
- The `Microsoft.EntityFrameworkCore` package must be installed in your project.
- Automatic migrations are recommended for development and testing environments. For production, review your migration strategy to avoid unintended schema changes.

## Usage Examples

### Controller with Repository Pattern

```csharp
[ApiController]
[Route("api/[controller]")]
public class CandidatesController : ControllerBase
{
    private readonly ICandidateRepository _candidateRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CandidatesController(ICandidateRepository candidateRepository, IUnitOfWork unitOfWork)
    {
        _candidateRepository = candidateRepository;
        _unitOfWork = unitOfWork;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Candidate>>> GetCandidates()
    {
        var candidates = await _candidateRepository.GetAllAsync();
        return Ok(candidates);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Candidate>> GetCandidate(int id)
    {
        var candidate = await _candidateRepository.GetByIdAsync(id);
        if (candidate == null)
        {
            return NotFound();
        }
        return Ok(candidate);
    }

    [HttpPost]
    public async Task<ActionResult<Candidate>> CreateCandidate(Candidate candidate)
    {
        await _candidateRepository.AddAsync(candidate);
        await _unitOfWork.SaveChangesAsync();
        return CreatedAtAction(nameof(GetCandidate), new { id = candidate.Id }, candidate);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCandidate(int id, Candidate candidate)
    {
        if (id != candidate.Id)
        {
            return BadRequest();
        }

        _candidateRepository.Update(candidate);
        await _unitOfWork.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCandidate(int id)
    {
        var candidate = await _candidateRepository.GetByIdAsync(id);
        if (candidate == null)
        {
            return NotFound();
        }

        _candidateRepository.Delete(candidate);
        await _unitOfWork.SaveChangesAsync();
        return NoContent();
    }
}
```

### Direct DbContext Usage

```csharp
[ApiController]
[Route("api/[controller]")]
public class EvaluationsController : ControllerBase
{
    private readonly DignusContext _context;

    public EvaluationsController(DignusContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Evaluation>>> GetEvaluations()
    {
        return await _context.Evaluations
            .Include(e => e.Candidate)
            .ToListAsync();
    }
}
```

## Available Models

The library provides these main entities:

- **Candidate**: Stores candidate information (Name, Email, CPF, Phone, Vacancy)
- **Recruiter**: Stores recruiter information (Name, Email)
- **Evaluation**: Links candidates to their evaluation results
- **Question**: Stores test questions
- **PortugueseTest**: Portuguese language test results
- **MathTest**: Mathematics test results
- **PsychologyTest**: Psychology test results
- **AudioSubmission**: Audio file submissions from candidates
- **VideoSubmission**: Video file submissions from candidates

## Repository Pattern

All repositories implement the `IBaseRepository<T>` interface with common operations:

- `GetAllAsync()`
- `GetByIdAsync(int id)`
- `AddAsync(T entity)`
- `Update(T entity)`
- `Delete(T entity)`

Use `IUnitOfWork` to manage transactions and save changes across multiple repositories.

## Environment-Specific Configuration

### Development

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=dignus_dev;Username=dev_user;Password=dev_pass"
  }
}
```

### Production

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=prod_host;Database=dignus_prod;Username=prod_user;Password=secure_pass;SSL Mode=Require"
  }
}
```

## Troubleshooting

### Common Issues

1. **Connection String**: Ensure PostgreSQL connection string is correctly formatted
2. **Migrations**: Run `dotnet ef database update` if tables don't exist
3. **Dependencies**: Verify all required NuGet packages are installed
4. **Namespace**: Add proper using statements for Dignus.Data

### Entity Framework Commands

```bash
# Add new migration
dotnet ef migrations add MigrationName --project Dignus.Data

# Update database
dotnet ef database update --project Dignus.Data

# Remove last migration
dotnet ef migrations remove --project Dignus.Data
```

## Support

For issues or questions about Dignus.Data integration, please refer to the project documentation or contact the development team.
