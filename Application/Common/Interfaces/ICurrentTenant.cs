namespace Application.Common.Interfaces
{
    public interface ICurrentTenant
    {
        // Null because a platform-level account (e.g. Developer) may not be associated with any institute.
        // Also if a user is unauthenticated, then it shall be null.
        // And also null for background jobs.
        Guid? InstituteId { get; }
    }
}
