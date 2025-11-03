namespace Dignus.Data.Models
{
    /// <summary>
    /// Status values for tracking the progress of any test or assessment
    /// </summary>
    public enum TestStatus
    {
        /// <summary>
        /// Test has not been started yet
        /// </summary>
        NotStarted = 1,
        
        /// <summary>
        /// Test is currently being taken
        /// </summary>
        InProgress = 2,
        
        /// <summary>
        /// Test has been completed and submitted
        /// </summary>
        Submitted = 3,
        
        /// <summary>
        /// Test has been evaluated and approved
        /// </summary>
        Approved = 4,
        
        /// <summary>
        /// Test has been evaluated and rejected
        /// </summary>
        Rejected = 5
    }
}