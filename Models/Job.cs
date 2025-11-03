namespace Dignus.Data.Models
{
    /// <summary>
    /// Represents a job position available for candidates to apply
    /// </summary>
    public class Job
    {
        /// <summary>
        /// Unique identifier for the job position
        /// </summary>
        public Guid Id { get; set; }
        
        /// <summary>
        /// Name or title of the job position
        /// </summary>
        public required string Name { get; set; } = null!;
        
        /// <summary>
        /// Job description and requirements
        /// </summary>
        public string? Description { get; set; }
        
        /// <summary>
        /// List of job requirements
        /// </summary>
        public string? Requirements { get; set; } // JSON array of strings
        
        /// <summary>
        /// Job location
        /// </summary>
        public string? Location { get; set; }
        
        /// <summary>
        /// Company offering the job
        /// </summary>
        public string? Company { get; set; }
        
        /// <summary>
        /// Job status (e.g., "Publicado", "Rascunho", "Encerrada")
        /// </summary>
        public required string Status { get; set; } = "Rascunho";
        
        /// <summary>
        /// Date when the job was published
        /// </summary>
        public DateTime? PublishedAt { get; set; }
        
        /// <summary>
        /// Date when the job expires
        /// </summary>
        public DateTime? ExpiresAt { get; set; }
        
        /// <summary>
        /// Owner/creator of the job posting
        /// </summary>
        public string? Owner { get; set; }
        
        /// <summary>
        /// Date when the job was created
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        /// <summary>
        /// Date when the job was last updated
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        
        /// <summary>
        /// Navigation property for job tags
        /// </summary>
        public virtual ICollection<JobTag> JobTags { get; set; } = new List<JobTag>();
        
        /// <summary>
        /// Navigation property for job applications
        /// </summary>
        public virtual ICollection<JobApplication> JobApplications { get; set; } = new List<JobApplication>();
    }
}