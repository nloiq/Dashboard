using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Dashboard.ViewModels.Admin
{
    public class TopUserViewModel
    {
         public string UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName => $"{FirstName} {LastName}";
        public string Email { get; set; }
        public int ActiveSessions { get; set; }
        public int TotalSessions { get; set; }
        public DateTime? LastSeen { get; set; }
    }
}