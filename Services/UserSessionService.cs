using Dashboard.Data;
using Dashboard.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Dashboard.Services
{
    public class UserSessionService : IUserSessionService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<UserSessionService> _logger;

        public UserSessionService(ApplicationDbContext context, ILogger<UserSessionService> logger)
        {
            _context = context;
            _logger = logger;
        }

        // Create session
        public async Task CreateSessionAsync(string userId, string sessionId, string ipAddress, string userAgent)
        {
            // Optional: End existing sessions for single-session policy
            var existingSessions = await _context.UserSessions
                .Where(s => s.UserId == userId && s.IsActive)
                .ToListAsync();

            foreach (var session in existingSessions)
            {
                session.IsActive = false;
            }

            // Prevent duplicate sessionId
            var duplicateSession = await _context.UserSessions.FirstOrDefaultAsync(s => s.SessionId == sessionId);
            if (duplicateSession != null)
            {
                _logger.LogWarning($"Session with ID {sessionId} already exists. Skipping creation.");
                return;
            }

            var userSession = new UserSession
            {
                UserId = userId,
                SessionId = sessionId,
                IpAddress = ipAddress,
                UserAgent = userAgent,
                LoginTime = DateTime.UtcNow,
                LastActivity = DateTime.UtcNow,
                IsActive = true
            };

            await _context.UserSessions.AddAsync(userSession);
            await _context.SaveChangesAsync();

            _logger.LogInformation($"Session created for user {userId}");
        }

        // End specific session
        public async Task EndSessionAsync(string sessionId)
        {
            var session = await _context.UserSessions
                .FirstOrDefaultAsync(s => s.SessionId == sessionId);

            if (session != null && session.IsActive)
            {
                session.IsActive = false;
                await _context.SaveChangesAsync();
                _logger.LogInformation($"Session {sessionId} ended");
            }
        }

        // End all sessions for a user (except current)
        public async Task EndAllUserSessionsAsync(string userId, string? currentSessionId = null)
        {
            var query = _context.UserSessions
                .Where(s => s.UserId == userId && s.IsActive);

            if (!string.IsNullOrEmpty(currentSessionId))
            {
                query = query.Where(s => s.SessionId != currentSessionId);
            }

            var sessions = await query.ToListAsync();

            foreach (var session in sessions)
            {
                session.IsActive = false;
            }

            await _context.SaveChangesAsync();
            _logger.LogInformation($"All sessions ended for user {userId}");
        }

        // Update last activity
        public async Task UpdateActivityAsync(string sessionId)
        {
            var session = await _context.UserSessions
                .FirstOrDefaultAsync(s => s.SessionId == sessionId);

            if (session != null && session.IsActive)
            {
                session.LastActivity = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        // Get all sessions for a user
        public async Task<List<UserSession>> GetUserSessionsAsync(string userId)
        {
            return await _context.UserSessions
                .Where(s => s.UserId == userId)
                .OrderByDescending(s => s.LastActivity)
                .ToListAsync();
        }

        // Get specific session
        public async Task<UserSession> GetSessionAsync(string sessionId)
        {
            return await _context.UserSessions
                .FirstOrDefaultAsync(s => s.SessionId == sessionId);
        }

        // Check if user has any active sessions
        public async Task<bool> IsUserActiveAsync(string userId)
        {
            return await _context.UserSessions
                .AnyAsync(s => s.UserId == userId && s.IsActive);
        }

        // Check if specific session is active
        public async Task<bool> IsSessionActiveAsync(string sessionId)
        {
            return await _context.UserSessions
                .AnyAsync(s => s.SessionId == sessionId && s.IsActive);
        }

        // Get count of active sessions for a user
        public async Task<int> GetActiveSessionsCountAsync(string userId)
        {
            return await _context.UserSessions
                .CountAsync(s => s.UserId == userId && s.IsActive);
        }

        // Clean up expired sessions (based on last activity)
        public async Task<int> CleanupExpiredSessionsAsync(int timeoutMinutes = 20)
        {
            var timeout = DateTime.UtcNow.AddMinutes(-timeoutMinutes);
            var expiredSessions = await _context.UserSessions
                .Where(s => s.IsActive && s.LastActivity < timeout)
                .ToListAsync();

            foreach (var session in expiredSessions)
            {
                session.IsActive = false;
            }

            await _context.SaveChangesAsync();

            if (expiredSessions.Any())
            {
                _logger.LogInformation($"Cleaned up {expiredSessions.Count} expired sessions");
            }

            return expiredSessions.Count;
        }
    }
}