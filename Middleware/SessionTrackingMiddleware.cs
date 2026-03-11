using Dashboard.Models;
using Dashboard.Services;
using Microsoft.AspNetCore.Identity;

namespace Dashboard.Middleware
{
    public class SessionTrackingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<SessionTrackingMiddleware> _logger;

        public SessionTrackingMiddleware(RequestDelegate next, ILogger<SessionTrackingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(
            HttpContext context,
            IUserSessionService sessionService,
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            // SOLUTION 3: Skip middleware for login/register paths to avoid race conditions
            var path = context.Request.Path.ToString().ToLower();
            if (path.Contains("/account/login") ||
                path.Contains("/account/register") ||
                path.Contains("/account/logout") ||
                path.Contains("/css/") ||
                path.Contains("/js/") ||
                path.Contains("/lib/"))
            {
                await _next(context);
                return;
            }

            // Skip for non-authenticated users
            if (!context.User?.Identity?.IsAuthenticated == true)
            {
                await _next(context);
                return;
            }

            try
            {
                var userId = userManager.GetUserId(context.User);
                var sessionId = context.Session.Id;

                if (string.IsNullOrEmpty(sessionId) || string.IsNullOrEmpty(userId))
                {
                    await _next(context);
                    return;
                }

                // SOLUTION 2: Add small delay to ensure session is saved (only for new sessions)
                var isNewSession = context.Items["IsNewSession"] as bool? ?? false;
                if (isNewSession)
                {
                    await Task.Delay(100);
                }

                // Update last activity
                await sessionService.UpdateActivityAsync(sessionId);

                // Check if session is still valid
                var userSessions = await sessionService.GetUserSessionsAsync(userId);
                var currentSession = userSessions.FirstOrDefault(s => s.SessionId == sessionId);

                if (currentSession == null)
                {
                    // Session not found in database - this might be a new session
                    _logger.LogWarning($"Session {sessionId} for user {userId} not found in database. This might be a new session.");

                    // Check if this is a very recent login (within last few seconds)
                    var sessionCreated = context.Items["SessionCreated"] as DateTime?;
                    if (sessionCreated.HasValue && (DateTime.UtcNow - sessionCreated.Value).TotalSeconds < 5)
                    {
                        _logger.LogInformation($"New session detected, allowing request");
                        await _next(context);
                        return;
                    }

                    // Session not found and not new, sign out
                    _logger.LogWarning($"Session {sessionId} for user {userId} not found. Signing out.");
                    await signInManager.SignOutAsync();
                    context.Session.Clear();
                    context.Response.Redirect("/Account/Login?message=Session expired. Please login again.");
                    return;
                }

                if (!currentSession.IsActive)
                {
                    _logger.LogWarning($"Session {sessionId} for user {userId} is inactive. Signing out.");

                    // Session was ended elsewhere, sign out
                    await signInManager.SignOutAsync();
                    context.Session.Clear();
                    context.Response.Redirect("/Account/Login?message=session_expired");
                    return;
                }

                // Check for session timeout (optional)
                var idleTime = DateTime.UtcNow - currentSession.LastActivity;
                if (idleTime.TotalMinutes > 30) // 30 minutes timeout
                {
                    _logger.LogInformation($"Session {sessionId} for user {userId} timed out due to inactivity");

                    await sessionService.EndSessionAsync(sessionId);
                    await signInManager.SignOutAsync();
                    context.Session.Clear();

                    context.Response.Redirect("/Account/Login?message=session_timeout");
                    return;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in session tracking middleware");
                // Don't block the request on error
            }

            await _next(context);
        }
    }
}