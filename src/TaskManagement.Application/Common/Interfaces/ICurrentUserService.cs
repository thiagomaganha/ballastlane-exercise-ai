namespace TaskManagement.Application.Common.Interfaces;

/// <summary>Provides identity information for the currently authenticated user.</summary>
public interface ICurrentUserService
{
    /// <summary>Gets the authenticated user's unique identifier.</summary>
    Guid UserId { get; }

    /// <summary>Gets a value indicating whether a user is currently authenticated.</summary>
    bool IsAuthenticated { get; }
}
