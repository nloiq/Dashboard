using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Dashboard.ViewModels.Admin
{
    public class RecentSessionViewModel
    {
         public string UserName { get; set; }
        public string Email { get; set; }
        public string SessionId { get; set; }
        public string IpAddress { get; set; }
        public DateTime LastActivity { get; set; }
        public bool IsMobile { get; set; }
        public string Browser { get; set; }
        public string OS { get; set; }
    }
}