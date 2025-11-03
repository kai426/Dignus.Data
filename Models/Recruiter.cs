namespace Dignus.Data.Models
{
    /// <summary>
    /// Represents an HR personnel responsible for managing candidates during recruitment
    /// </summary>
    public class Recruiter
    {
        /// <summary>
        /// Unique identifier for the recruiter
        /// </summary>
        public Guid Id { get; set; }
        
        /// <summary>
        /// Full name of the recruiter
        /// </summary>
        public required string Name { get; set; }
        
        /// <summary>
        /// Email address for contacting the recruiter
        /// </summary>
        public required string Email { get; set; }
        
        /// <summary>
        /// Date and time when the recruiter account was created
        /// </summary>
        public DateTimeOffset CreatedAt { get; set; }
    }
}
