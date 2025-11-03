using Dignus.Data.Models.Consent;
using Dignus.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Dignus.Data.Repositories;

public class CandidateConsentRepository : ICandidateConsentRepository
{
    private readonly DignusContextNew _context;

    public CandidateConsentRepository(DignusContextNew context)
    {
        _context = context;
    }

    public async Task<CandidateConsent?> GetByCpfAsync(string cpf)
    {
        return await _context.CandidateConsents
            .Where(c => c.CPF == cpf)
            .OrderByDescending(c => c.CreatedAt)
            .FirstOrDefaultAsync();
    }

    public async Task<CandidateConsent?> GetByCandidateIdAsync(Guid candidateId)
    {
        return await _context.CandidateConsents
            .Where(c => c.CandidateId == candidateId)
            .OrderByDescending(c => c.CreatedAt)
            .FirstOrDefaultAsync();
    }

    public async Task<CandidateConsent> CreateConsentAsync(CandidateConsent consent)
    {
        await _context.CandidateConsents.AddAsync(consent);
        await _context.SaveChangesAsync();
        return consent;
    }

    public async Task<bool> HasAcceptedAllConsentsAsync(string cpf)
    {
        var consent = await GetByCpfAsync(cpf);

        if (consent == null)
            return false;

        return consent.AcceptedPrivacyPolicy &&
               consent.AcceptedDataSharing &&
               consent.AcceptedCreditAnalysis;
    }
}
