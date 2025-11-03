namespace Dignus.Data.Models
{
    /// <summary>
    /// Represents a tag that can be assigned to candidates for categorization and filtering
    /// </summary>
    public class Tag
    {
        /// <summary>
        /// Unique identifier for the tag
        /// </summary>
        public Guid Id { get; set; }
        
        /// <summary>
        /// Name of the tag (e.g., "Accessibility", "Remote Work", "Senior Level")
        /// </summary>
        public required string Name { get; set; } = null!;
        
        /// <summary>
        /// Color code for UI display (hex format, e.g., "#FF5733")
        /// </summary>
        public string? Color { get; set; }
        
        /// <summary>
        /// Icon name or identifier for UI display (e.g., "accessibility", "remote", "star")
        /// </summary>
        public string? Icon { get; set; }
        
        /// <summary>
        /// Collection of candidates that have this tag
        /// </summary>
        public ICollection<Candidate> Candidates { get; } = new List<Candidate>();
    }
}
