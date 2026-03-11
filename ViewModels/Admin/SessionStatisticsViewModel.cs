namespace Dashboard.ViewModels.Admin
{
    public class SessionStatisticsViewModel
    {
        public int TotalActiveSessions { get; set; }
        public int TotalUsersWithActiveSessions { get; set; }
        public int TotalSessionsToday { get; set; }
        public int TotalExpiredSessions { get; set; }
        public int TotalSessionsThisWeek { get; set; }
        public int TotalSessionsThisMonth { get; set; }
        public Dictionary<string, int> SessionsByDevice { get; set; } = new();
        public Dictionary<string, int> SessionsByBrowser { get; set; } = new();
        public List<HourlyActivity> HourlyActivity { get; set; } = new();
    }

    public class HourlyActivity
    {
        public int Hour { get; set; }
        public int SessionCount { get; set; }
        public string DisplayHour => $"{Hour}:00 - {Hour + 1}:00";
    }
}