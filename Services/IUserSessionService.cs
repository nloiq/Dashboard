using Dashboard.Models;

namespace Dashboard.Services
{
    public interface IUserSessionService
    {
        // Basic session management
        Task CreateSessionAsync(string userId, string sessionId, string ipAddress, string userAgent);
        Task EndSessionAsync(string sessionId);
        Task EndAllUserSessionsAsync(string userId, string? currentSessionId = null);
        Task UpdateActivityAsync(string sessionId);

        // Query methods
        Task<List<UserSession>> GetUserSessionsAsync(string userId);
        Task<UserSession> GetSessionAsync(string sessionId);
        Task<bool> IsUserActiveAsync(string userId);
        Task<bool> IsSessionActiveAsync(string sessionId);
        Task<int> GetActiveSessionsCountAsync(string userId);

        // Maintenance
        Task<int> CleanupExpiredSessionsAsync(int timeoutMinutes = 20);
    }
}
