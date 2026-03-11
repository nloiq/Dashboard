using Dashboard.Models;

namespace Dashboard.ViewModels.Admin
{
    public class UserSessionAdminViewModel
    {
        public string UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string FullName => $"{FirstName} {LastName}";
        public List<UserSession> Sessions { get; set; } = new List<UserSession>();

        // Calculated properties
        public bool HasActiveSessions => Sessions.Any(s => s.IsActive);
        public int ActiveSessionsCount => Sessions.Count(s => s.IsActive);
        public int TotalSessionsCount => Sessions.Count;
        public DateTime? LastSessionActivity => Sessions.MaxBy(s => s.LastActivity)?.LastActivity;
        public string LastSessionLocation => GetLastSessionLocation();

        private string GetLastSessionLocation()
        {
            var lastSession = Sessions.OrderByDescending(s => s.LastActivity).FirstOrDefault();
            if (lastSession?.IpAddress == null) return "Unknown";

            // You can integrate with IP geolocation service here
            return lastSession.IpAddress;
        }
    }
}