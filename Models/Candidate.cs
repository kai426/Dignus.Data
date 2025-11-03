namespace Dignus.Data.Models
{
    /// <summary>
    /// Status values for tracking a candidate's progress through the recruitment process
    /// </summary>
    public enum CandidateStatus
    {
        /// <summary>
        /// Candidate is currently going through the assessment process
        /// </summary>
        InProcess = 1,

        /// <summary>
        /// Candidate has been approved for the position
        /// </summary>
        Approved = 2,

        /// <summary>
        /// Candidate has been rejected
        /// </summary>
        Rejected = 3,
    }

    /// <summary>
    /// Represents a job applicant with personal information, test results, and recruitment status
    /// </summary>
    public class Candidate
    {
        /// <summary>
        /// Unique identifier for the candidate
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Full name of the candidate
        /// </summary>
        public required string Name { get; set; } = null!;

        /// <summary>
        /// Brazilian individual taxpayer registry number
        /// </summary>
        public required string Cpf { get; set; } = null!;

        /// <summary>
        /// Email address for contact
        /// </summary>
        public required string Email { get; set; } = null!;

        /// <summary>
        /// Phone number for contact
        /// </summary>
        public string? Phone { get; set; }

        /// <summary>
        /// Date of birth
        /// </summary>
        public required DateTime BirthDate { get; set; }

        /// <summary>
        /// Current status in the recruitment process
        /// </summary>
        public CandidateStatus Status { get; set; } = CandidateStatus.InProcess;

        /// <summary>
        /// When the candidate record was created
        /// </summary>
        public DateTimeOffset CreatedAt { get; set; }

        /// <summary>
        /// Foreign key identifier for the job position the candidate is applying for
        /// </summary>
        public Guid JobId { get; set; }

        /// <summary>
        /// Foreign key identifier for the recruiter assigned to this candidate
        /// </summary>
        public Guid RecruiterId { get; set; }

        // Gupy Integration
        /// <summary>
        /// External ID from Gupy recruitment system
        /// </summary>
        public string? GupyId { get; set; }

        /// <summary>
        /// Last synchronization timestamp with Gupy system
        /// </summary>
        public DateTimeOffset? GupyLastSync { get; set; }

        // LGPD Consent
        /// <summary>
        /// Indicates if candidate has accepted LGPD terms
        /// </summary>
        public bool HasAcceptedLGPD { get; set; }

        /// <summary>
        /// Timestamp when LGPD consent was given
        /// </summary>
        public DateTimeOffset? LGPDAcceptedAt { get; set; }

        /// <summary>
        /// Indicates if the candidate account is active
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Tags assigned to this candidate for categorization and filtering
        /// </summary>
        public ICollection<Tag> Tags { get; } = new List<Tag>();

        /// <summary>
        /// Final evaluation of the candidate's performance
        /// </summary>
        public Evaluation? Evaluation { get; set; }

        /// <summary>
        /// Recruiter assigned to this candidate
        /// </summary>
        public Recruiter? Recruiter { get; set; }

        /// <summary>
        /// Job position the candidate is applying for
        /// </summary>
        public Job Job { get; set; } = null!;
    }
}
