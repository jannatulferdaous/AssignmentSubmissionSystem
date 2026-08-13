using AssignmentSubmissionSystem.Domain.Entities;

namespace AssignmentSubmissionSystem.Application.Common.Interfaces;

public interface IJwtTokenGenerator
{
    /// <summary>
    /// Issues a signed JWT for the given user, embedding their id, email, and role as claims.
    /// </summary>
    string GenerateToken(User user);
}
