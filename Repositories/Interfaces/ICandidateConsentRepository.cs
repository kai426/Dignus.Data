using Dignus.Data.Models.Consent;

namespace Dignus.Data.Repositories.Interfaces;

public interface ICandidateConsentRepository
{
    Task<CandidateConsent?> GetByCpfAsync(string cpf);
    Task<CandidateConsent?> GetByCandidateIdAsync(Guid candidateId);
    Task<CandidateConsent> CreateConsentAsync(CandidateConsent consent);
    Task<bool> HasAcceptedAllConsentsAsync(string cpf);
}
