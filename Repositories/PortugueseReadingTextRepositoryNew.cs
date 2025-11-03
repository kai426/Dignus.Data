using Dignus.Data.Models.Specialized;
using Dignus.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Dignus.Data.Repositories;

/// <summary>
/// Repository for Portuguese reading texts (new unified schema)
/// </summary>
public class PortugueseReadingTextRepositoryNew : IPortugueseReadingTextRepositoryNew
{
    private readonly DignusContextNew _context;

    public PortugueseReadingTextRepositoryNew(DignusContextNew context)
    {
        _context = context;
    }

    public async Task<PortugueseReadingText?> GetByIdAsync(Guid id)
    {
        return await _context.PortugueseReadingTexts
            .FirstOrDefaultAsync(rt => rt.Id == id);
    }

    public async Task<List<PortugueseReadingText>> GetActiveTextsAsync()
    {
        return await _context.PortugueseReadingTexts
            .Where(rt => rt.IsActive)
            .OrderBy(rt => rt.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<PortugueseReadingText>> GetByDifficultyAsync(string difficulty)
    {
        return await _context.PortugueseReadingTexts
            .Where(rt => rt.IsActive && rt.DifficultyLevel == difficulty)
            .ToListAsync();
    }

    public async Task<PortugueseReadingText?> GetRandomTextAsync(string? difficulty = null)
    {
        var query = _context.PortugueseReadingTexts
            .Where(rt => rt.IsActive);

        if (!string.IsNullOrEmpty(difficulty))
        {
            query = query.Where(rt => rt.DifficultyLevel == difficulty);
        }

        // Random selection using GUID ordering (simple but not perfectly random)
        return await query
            .OrderBy(rt => Guid.NewGuid())
            .FirstOrDefaultAsync();
    }

    public async Task AddAsync(PortugueseReadingText readingText)
    {
        await _context.PortugueseReadingTexts.AddAsync(readingText);
    }

    public Task UpdateAsync(PortugueseReadingText readingText)
    {
        readingText.UpdatedAt = DateTimeOffset.UtcNow;
        readingText.Version++; // Increment version
        _context.PortugueseReadingTexts.Update(readingText);
        return Task.CompletedTask;
    }

    public async Task DeactivateAsync(Guid id)
    {
        var text = await GetByIdAsync(id);
        if (text != null)
        {
            text.IsActive = false;
            text.UpdatedAt = DateTimeOffset.UtcNow;
            _context.PortugueseReadingTexts.Update(text);
        }
    }

    public async Task SaveAsync()
    {
        await _context.SaveChangesAsync();
    }
}
