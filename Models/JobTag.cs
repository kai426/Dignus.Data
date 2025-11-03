namespace Dignus.Data.Models
{
    /// <summary>
    /// Represents a tag associated with a job (e.g., company name, status)
    /// </summary>
    public class JobTag
    {
        /// <summary>
        /// Unique identifier for the job tag
        /// </summary>
        public Guid Id { get; set; }
        
        /// <summary>
        /// Foreign key to the associated job
        /// </summary>
        public Guid JobId { get; set; }
        
        /// <summary>
        /// Tag label/text
        /// </summary>
        public required string Label { get; set; } = null!;
        
        /// <summary>
        /// Tag tone for styling ("brand", "success", "neutral", etc.)
        /// </summary>
        public string Tone { get; set; } = "neutral";
        
        /// <summary>
        /// Navigation property to the associated job
        /// </summary>
        public virtual Job Job { get; set; } = null!;
        
        /// <summary>
        /// Date when the tag was created
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}