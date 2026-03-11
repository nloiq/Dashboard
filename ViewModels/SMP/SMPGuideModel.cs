using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Dashboard.ViewModels.SMP
{
    public class SMPGuideModel
   {
        public void OnGet()
        {
            // Any initialization if needed
        }
    }

    public class SMPDetail
    {
        public string? Name { get; set; }
        public string? Value { get; set; }
        public string? Subsystem { get; set; }
        public string? Description { get; set; }
        public string? Details { get; set; }
    }
}