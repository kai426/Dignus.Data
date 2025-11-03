namespace Dignus.Data.Models
{
    /// <summary>
    /// Represents the final assessment of a candidate's performance across all tests and evaluations
    /// </summary>
    public class Evaluation
    {
        /// <summary>
        /// Unique identifier for the evaluation
        /// </summary>
        public Guid Id { get; set; }
        
        /// <summary>
        /// Score achieved on the Portuguese language proficiency test
        /// </summary>
        public int? PortugueseTestFeedback { get; set; }
        
        /// <summary>
        /// Feedback and comments on the candidate's math test performance
        /// </summary>
        public string? MathTestFeedback { get; set; }
        
        /// <summary>
        /// Feedback and comments on the candidate's video interview submissions
        /// </summary>
        public string? VideoInterviewFeedback { get; set; }
        
        /// <summary>
        /// Psychological assessment profile and personality analysis
        /// </summary>
        public string? PsychologyTestFeedback { get; set; }
        
        /// <summary>
        /// Date and time when the evaluation was completed
        /// </summary>
        public DateTimeOffset EvaluatedAt { get; set; }

        /// <summary>
        /// The candidate who was evaluated
        /// </summary>
        public Candidate Candidate { get; set; } = null!;
    }
}
