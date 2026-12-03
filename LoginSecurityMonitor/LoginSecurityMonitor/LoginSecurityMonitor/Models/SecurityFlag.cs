using System;
using System.Collections.Generic;

namespace LoginSecurityMonitor.Models
{
    public class SecurityFlag
    {
        public string PolicyName { get; set; } = string.Empty;

        public string Reason { get; set; } = string.Empty;

        public DateTime DetectionTime { get; set; } = DateTime.UtcNow;

        public List<LoginRecord> RelatedRecords { get; set; } = new();
    }
}