using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Dashboard.Models;
using Dashboard.Services;
using Dashboard.ViewModels.Admin;
using Dashboard.Data;

namespace Dashboard.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IUserSessionService _sessionService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly IStringLocalizer<AdminController> _localizer;
        private readonly ILogger<AdminController> _logger;

        public AdminController(
            IUserSessionService sessionService,
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext context,
            IStringLocalizer<AdminController> localizer,
            ILogger<AdminController> logger)
        {
            _sessionService = sessionService;
            _userManager = userManager;
            _context = context;
            _localizer = localizer;
            _logger = logger;
        }

        #region Session Management

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> UserSessions(string searchTerm = "", string status = "all", string dateRange = "all", int page = 1)
        {
            ViewBag.SearchTerm = searchTerm;
            ViewBag.Status = status;
            ViewBag.DateRange = dateRange;
            ViewBag.CurrentPage = page;

            var users = await _userManager.Users.ToListAsync();
            var viewModel = new List<UserSessionAdminViewModel>();

            foreach (var user in users)
            {
                // Apply search filter
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    var searchTermLower = searchTerm.ToLower();
                    if (!user.Email.ToLower().Contains(searchTermLower) &&
                        !user.FirstName.ToLower().Contains(searchTermLower) &&
                        !user.LastName.ToLower().Contains(searchTermLower))
                    {
                        continue;
                    }
                }

                var sessions = await _sessionService.GetUserSessionsAsync(user.Id);

                // Apply status filter
                if (status == "active")
                {
                    sessions = sessions.Where(s => s.IsActive).ToList();
                }
                else if (status == "expired")
                {
                    sessions = sessions.Where(s => !s.IsActive).ToList();
                }

                // Apply date range filter
                if (dateRange != "all")
                {
                    var now = DateTime.UtcNow;
                    sessions = dateRange switch
                    {
                        "today" => sessions.Where(s => s.LoginTime.Date == now.Date).ToList(),
                        "week" => sessions.Where(s => s.LoginTime >= now.AddDays(-7)).ToList(),
                        "month" => sessions.Where(s => s.LoginTime >= now.AddMonths(-1)).ToList(),
                        _ => sessions
                    };
                }

                if (sessions.Any())
                {
                    viewModel.Add(new UserSessionAdminViewModel
                    {
                        UserId = user.Id,
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                        Email = user.Email,
                        Sessions = sessions
                    });
                }
            }

            // Pagination
            int pageSize = 10;
            var totalItems = viewModel.Count;
            var items = viewModel.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            ViewBag.TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            ViewBag.HasPreviousPage = page > 1;
            ViewBag.HasNextPage = page < ViewBag.TotalPages;

            return View(items);
        }

        [HttpGet]
        public async Task<IActionResult> UserSessionDetails(string userId)
        {
            if (string.IsNullOrEmpty(userId))
            {
                return NotFound();
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound();
            }

            var sessions = await _sessionService.GetUserSessionsAsync(userId);

            var viewModel = new UserSessionAdminViewModel
            {
                UserId = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Sessions = sessions
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EndUserSession(string sessionId, string returnUrl = null)
        {
            try
            {
                var session = await _sessionService.GetSessionAsync(sessionId);
                if (session == null)
                {
                    TempData["ErrorMessage"] = _localizer["Session not found"].Value;
                    return RedirectToAction(nameof(UserSessions));
                }

                await _sessionService.EndSessionAsync(sessionId);

                _logger.LogInformation($"Admin ended session {sessionId} for user {session.UserId}");
                TempData["SuccessMessage"] = _localizer["Session ended successfully"].Value;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error ending session");
                TempData["ErrorMessage"] = _localizer["Error ending session"].Value;
            }

            if (!string.IsNullOrEmpty(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction(nameof(UserSessions));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EndAllUserSessions(string userId)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    TempData["ErrorMessage"] = _localizer["User not found"].Value;
                    return RedirectToAction(nameof(UserSessions));
                }

                await _sessionService.EndAllUserSessionsAsync(userId);

                _logger.LogInformation($"Admin ended all sessions for user {userId}");
                TempData["SuccessMessage"] = string.Format(_localizer["All sessions for {0} ended successfully"].Value, user.Email);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error ending all user sessions");
                TempData["ErrorMessage"] = _localizer["Error ending sessions"].Value;
            }

            return RedirectToAction(nameof(UserSessions));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EndMultipleSessions([FromForm] string[] sessionIds)
        {
            try
            {
                if (sessionIds == null || !sessionIds.Any())
                {
                    TempData["ErrorMessage"] = _localizer["No sessions selected"].Value;
                    return RedirectToAction(nameof(UserSessions));
                }

                int endedCount = 0;
                foreach (var sessionId in sessionIds)
                {
                    var session = await _sessionService.GetSessionAsync(sessionId);
                    if (session != null && session.IsActive)
                    {
                        await _sessionService.EndSessionAsync(sessionId);
                        endedCount++;
                    }
                }

                _logger.LogInformation($"Admin ended {endedCount} sessions");
                TempData["SuccessMessage"] = string.Format(_localizer["{0} sessions ended successfully"].Value, endedCount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error ending multiple sessions");
                TempData["ErrorMessage"] = _localizer["Error ending sessions"].Value;
            }

            return RedirectToAction(nameof(UserSessions));
        }

        #endregion

        #region Session Monitoring

        [HttpGet]
        public async Task<IActionResult> LiveSessions()
        {
            var activeUsers = new List<object>();
            var users = await _userManager.Users.ToListAsync();

            foreach (var user in users)
            {
                var activeCount = await _sessionService.GetActiveSessionsCountAsync(user.Id);
                if (activeCount > 0)
                {
                    var sessions = await _sessionService.GetUserSessionsAsync(user.Id);
                    var activeSessions = sessions.Where(s => s.IsActive).ToList();

                    foreach (var session in activeSessions)
                    {
                        activeUsers.Add(new
                        {
                            UserId = user.Id,
                            UserName = $"{user.FirstName} {user.LastName}",
                            Email = user.Email,
                            SessionId = session.SessionId,
                            IpAddress = session.IpAddress,
                            UserAgent = session.UserAgent,
                            LoginTime = session.LoginTime,
                            LastActivity = session.LastActivity,
                            Duration = DateTime.UtcNow - session.LoginTime,
                            Device = GetDeviceType(session.UserAgent),
                            Browser = GetBrowserName(session.UserAgent),
                            OS = GetOSName(session.UserAgent)
                        });
                    }
                }
            }

            return View(activeUsers);
        }

        [HttpGet]
        public async Task<IActionResult> SessionStatistics()
        {
            var statistics = new SessionStatisticsViewModel();
            var allSessions = new List<UserSession>();
            var users = await _userManager.Users.ToListAsync();

            foreach (var user in users)
            {
                var sessions = await _sessionService.GetUserSessionsAsync(user.Id);
                allSessions.AddRange(sessions);
            }

            // Calculate statistics
            statistics.TotalActiveSessions = allSessions.Count(s => s.IsActive);
            statistics.TotalUsersWithActiveSessions = allSessions
                .Where(s => s.IsActive)
                .Select(s => s.UserId)
                .Distinct()
                .Count();

            var today = DateTime.UtcNow.Date;
            statistics.TotalSessionsToday = allSessions.Count(s => s.LoginTime.Date == today);
            statistics.TotalExpiredSessions = allSessions.Count(s => !s.IsActive);

            var weekAgo = DateTime.UtcNow.AddDays(-7);
            statistics.TotalSessionsThisWeek = allSessions.Count(s => s.LoginTime >= weekAgo);

            var monthAgo = DateTime.UtcNow.AddMonths(-1);
            statistics.TotalSessionsThisMonth = allSessions.Count(s => s.LoginTime >= monthAgo);

            // Sessions by device
            statistics.SessionsByDevice = allSessions
                .GroupBy(s => GetDeviceType(s.UserAgent))
                .ToDictionary(g => g.Key, g => g.Count());

            // Sessions by browser
            statistics.SessionsByBrowser = allSessions
                .GroupBy(s => GetBrowserName(s.UserAgent))
                .ToDictionary(g => g.Key, g => g.Count());

            // Hourly activity (last 24 hours)
            var last24Hours = DateTime.UtcNow.AddHours(-24);
            var recentSessions = allSessions.Where(s => s.LoginTime >= last24Hours).ToList();

            for (int hour = 0; hour < 24; hour++)
            {
                var startHour = DateTime.UtcNow.Date.AddHours(hour);
                var endHour = startHour.AddHours(1);

                var count = recentSessions.Count(s =>
                    s.LoginTime >= startHour && s.LoginTime < endHour);

                statistics.HourlyActivity.Add(new HourlyActivity
                {
                    Hour = hour,
                    SessionCount = count
                });
            }

            return View(statistics);
        }

        [HttpGet]
        public async Task<IActionResult> SessionHistory(string userId, DateTime? fromDate, DateTime? toDate)
        {
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction(nameof(UserSessions));
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound();
            }

            var sessions = await _sessionService.GetUserSessionsAsync(userId);

            // Apply date filters
            if (fromDate.HasValue)
            {
                sessions = sessions.Where(s => s.LoginTime >= fromDate.Value.ToUniversalTime()).ToList();
            }
            if (toDate.HasValue)
            {
                sessions = sessions.Where(s => s.LoginTime <= toDate.Value.ToUniversalTime().AddDays(1)).ToList();
            }

            var viewModel = new UserSessionAdminViewModel
            {
                UserId = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Sessions = sessions.OrderByDescending(s => s.LoginTime).ToList()
            };

            ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd");
            ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd");

            return View(viewModel);
        }

        #endregion

        #region Maintenance

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CleanupExpiredSessions()
        {
            try
            {
                int cleanedCount = await _sessionService.CleanupExpiredSessionsAsync(30);

                _logger.LogInformation($"Admin cleaned up {cleanedCount} expired sessions");
                TempData["SuccessMessage"] = string.Format(_localizer["{0} expired sessions cleaned up"].Value, cleanedCount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cleaning up expired sessions");
                TempData["ErrorMessage"] = _localizer["Error cleaning up sessions"].Value;
            }

            return RedirectToAction(nameof(SessionStatistics));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForceLogoutUser(string userId)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    TempData["ErrorMessage"] = _localizer["User not found"].Value;
                    return RedirectToAction(nameof(UserSessions));
                }

                // End all sessions
                await _sessionService.EndAllUserSessionsAsync(userId);

                // Update security stamp to invalidate any remaining sessions
                await _userManager.UpdateSecurityStampAsync(user);

                _logger.LogWarning($"Admin force logged out user {userId}");
                TempData["SuccessMessage"] = string.Format(_localizer["User {0} has been force logged out"].Value, user.Email);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error force logging out user");
                TempData["ErrorMessage"] = _localizer["Error force logging out user"].Value;
            }

            return RedirectToAction(nameof(UserSessions));
        }

        #endregion

        #region API Endpoints (for AJAX)

        [HttpGet]
        public async Task<IActionResult> GetActiveSessionsCount()
        {
            var users = await _userManager.Users.ToListAsync();
            int totalActive = 0;

            foreach (var user in users)
            {
                totalActive += await _sessionService.GetActiveSessionsCountAsync(user.Id);
            }

            return Json(new { count = totalActive });
        }

        [HttpGet]
        public async Task<IActionResult> GetUserSessionStatus(string userId)
        {
            var isActive = await _sessionService.IsUserActiveAsync(userId);
            var activeCount = await _sessionService.GetActiveSessionsCountAsync(userId);
            var sessions = await _sessionService.GetUserSessionsAsync(userId);
            var activeSessions = sessions.Where(s => s.IsActive).ToList();

            return Json(new
            {
                isActive,
                activeCount,
                sessions = activeSessions.Select(s => new
                {
                    s.SessionId,
                    s.IpAddress,
                    LoginTime = s.LoginTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    LastActivity = s.LastActivity.ToString("yyyy-MM-dd HH:mm:ss"),
                    Duration = (DateTime.UtcNow - s.LoginTime).ToString(@"hh\:mm\:ss"),
                    Device = GetDeviceType(s.UserAgent),
                    Browser = GetBrowserName(s.UserAgent)
                })
            });
        }

        #endregion

        #region Helper Methods

        private string GetDeviceType(string userAgent)
        {
            if (string.IsNullOrEmpty(userAgent)) return "Unknown";

            userAgent = userAgent.ToLower();

            if (userAgent.Contains("mobile") || userAgent.Contains("android") ||
                userAgent.Contains("iphone") || userAgent.Contains("ipad"))
                return "Mobile";

            if (userAgent.Contains("tablet") || userAgent.Contains("ipad"))
                return "Tablet";

            return "Desktop";
        }

        private string GetBrowserName(string userAgent)
        {
            if (string.IsNullOrEmpty(userAgent)) return "Unknown";

            if (userAgent.Contains("Chrome") && !userAgent.Contains("Edg")) return "Chrome";
            if (userAgent.Contains("Firefox")) return "Firefox";
            if (userAgent.Contains("Safari") && !userAgent.Contains("Chrome")) return "Safari";
            if (userAgent.Contains("Edg")) return "Edge";
            if (userAgent.Contains("MSIE") || userAgent.Contains("Trident")) return "Internet Explorer";

            return "Other";
        }

        private string GetOSName(string userAgent)
        {
            if (string.IsNullOrEmpty(userAgent)) return "Unknown";

            if (userAgent.Contains("Windows NT 10.0")) return "Windows 10/11";
            if (userAgent.Contains("Windows NT 6.3")) return "Windows 8.1";
            if (userAgent.Contains("Windows NT 6.2")) return "Windows 8";
            if (userAgent.Contains("Windows NT 6.1")) return "Windows 7";
            if (userAgent.Contains("Mac OS X")) return "macOS";
            if (userAgent.Contains("Linux")) return "Linux";
            if (userAgent.Contains("Android")) return "Android";
            if (userAgent.Contains("iPhone") || userAgent.Contains("iPad")) return "iOS";

            return "Unknown";
        }

        #endregion

[HttpGet]
public async Task<IActionResult> GetDashboardStats()
{
    var users = await _userManager.Users.ToListAsync();
    var allSessions = new List<UserSession>();
    var today = DateTime.UtcNow.Date;
    
    foreach (var user in users)
    {
        var sessions = await _sessionService.GetUserSessionsAsync(user.Id);
        allSessions.AddRange(sessions);
    }
    
    return Json(new
    {
        totalUsers = users.Count,
        activeSessions = allSessions.Count(s => s.IsActive),
        activeUsers = allSessions.Where(s => s.IsActive).Select(s => s.UserId).Distinct().Count(),
        sessionsToday = allSessions.Count(s => s.LoginTime.Date == today)
    });
}

[HttpGet]
public async Task<IActionResult> GetRecentSessions()
{
    try
    {
        var users = await _userManager.Users.ToListAsync();
        var recentSessions = new List<RecentSessionViewModel>();
        
        foreach (var user in users)
        {
            try
            {
                var sessions = await _sessionService.GetUserSessionsAsync(user.Id);
                var activeSessions = sessions?
                    .Where(s => s.IsActive)
                    .OrderByDescending(s => s.LastActivity)
                    .Take(5) ?? new List<UserSession>();
                
                foreach (var session in activeSessions)
                {
                    recentSessions.Add(new RecentSessionViewModel
                    {
                        UserName = $"{user.FirstName ?? ""} {user.LastName ?? ""}".Trim(),
                        Email = user.Email ?? "",
                        SessionId = session.SessionId,
                        IpAddress = session.IpAddress ?? "Unknown",
                        LastActivity = session.LastActivity,
                        IsMobile = session.UserAgent?.Contains("Mobile", StringComparison.OrdinalIgnoreCase) ?? false,
                        Browser = GetBrowserName(session.UserAgent),
                        OS = GetOSName(session.UserAgent)
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting sessions for user {user.Id}");
            }
        }
        
        var orderedSessions = recentSessions
            .OrderByDescending(s => s.LastActivity)
            .Take(5)
            .ToList();
        
        return Json(orderedSessions);
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error in GetRecentSessions");
        return Json(new List<RecentSessionViewModel>());
    }
}
[HttpGet]
public async Task<IActionResult> GetTopUsers()
{
    var users = await _userManager.Users.ToListAsync();
    var topUsers = new List<TopUserViewModel>();
    
    foreach (var user in users)
    {
        var sessions = await _sessionService.GetUserSessionsAsync(user.Id);
        topUsers.Add(new TopUserViewModel
        {
              UserId = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            ActiveSessions = sessions.Count(s => s.IsActive),
            TotalSessions = sessions.Count,
            LastSeen = sessions.MaxBy(s => s.LastActivity)?.LastActivity
        });
    }
    
    var orderedUsers = topUsers
        .OrderByDescending(u => u.ActiveSessions)
        .ThenByDescending(u => u.TotalSessions)
        .ToList();
    
    return Json(orderedUsers);
}

[HttpGet]
public async Task<IActionResult> GetSessionTrends()
{
    var days = 7;
    var labels = new List<string>();
    var data = new List<int>();
    
    for (int i = days - 1; i >= 0; i--)
    {
        var date = DateTime.UtcNow.Date.AddDays(-i);
        labels.Add(date.ToString("ddd"));
        
        var users = await _userManager.Users.ToListAsync();
        var count = 0;
        
        foreach (var user in users)
        {
            var sessions = await _sessionService.GetUserSessionsAsync(user.Id);
            count += sessions.Count(s => s.IsActive && s.LastActivity.Date == date);
        }
        
        data.Add(count);
    }
    
    return Json(new { labels, sessions = data });
}
    }
}