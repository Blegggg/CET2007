using System;

namespace LoginSecurityMonitor.Models
{
    public class LoginRecord
    {
        public int RecordId { get; set; }

        public string Username { get; set; } = string.Empty;

        public DateTime LoginTime { get; set; }

        public string IpAddress { get; set; } = string.Empty;

        public bool IsSuccessful { get; set; }
    }
}