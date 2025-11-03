namespace Dignus.Data.Models
{
    /// <summary>
    /// Represents a candidate's application to a job
    /// </summary>
    public class JobApplication
    {
        /// <summary>
        /// Unique identifier for the job application
        /// </summary>
        public Guid Id { get; set; }
        
        /// <summary>
        /// Foreign key to the job being applied to
        /// </summary>
        public Guid JobId { get; set; }
        
        /// <summary>
        /// Foreign key to the candidate applying
        /// </summary>
        public Guid CandidateId { get; set; }
        
        /// <summary>
        /// Optional cover letter from the candidate
        /// </summary>
        public string? CoverLetter { get; set; }
        
        /// <summary>
        /// Additional documents submitted (JSON array of file paths/URLs)
        /// </summary>
        public string? AdditionalDocuments { get; set; }
        
        /// <summary>
        /// Application status (e.g., "Pending", "Under Review", "Accepted", "Rejected")
        /// </summary>
        public string Status { get; set; } = "Pending";
        
        /// <summary>
        /// Date when the application was submitted
        /// </summary>
        public DateTime AppliedAt { get; set; } = DateTime.UtcNow;
        
        /// <summary>
        /// Date when the application was last updated
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        
        /// <summary>
        /// Navigation property to the associated job
        /// </summary>
        public virtual Job Job { get; set; } = null!;
        
        /// <summary>
        /// Navigation property to the associated candidate
        /// </summary>
        public virtual Candidate Candidate { get; set; } = null!;
    }
}