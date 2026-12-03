using System;
using System.Text.Json.Serialization;

namespace LoginSecurityMonitor.Models
{
    public class LoginRecord
    {
        [JsonRequired]
        public int RecordId { get; set; }

        [JsonRequired]
        public string Username { get; set; } = string.Empty;

        [JsonRequired]
        public DateTime LoginTime { get; set; }

        [JsonRequired]
        public string IpAddress { get; set; } = string.Empty;

        [JsonRequired]
        public bool IsSuccessful { get; set; }
    }
}