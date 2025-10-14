using System;
using System.Collections.Generic;

namespace _2025Grp005.Models
{
    public class DashboardViewModel
    {
        public int TotalApplications { get; set; }
        public IEnumerable<object> GenderStats { get; set; }
        public IEnumerable<object> AgeStats { get; set; }
        public IEnumerable<object> StatusStats { get; set; }
    }
}
