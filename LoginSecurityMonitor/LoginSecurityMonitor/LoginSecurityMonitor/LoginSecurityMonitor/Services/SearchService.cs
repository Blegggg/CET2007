using LoginSecurityMonitor.Models;

namespace LoginSecurityMonitor.Services
{
    public class SearchService
    {
        public List<LoginRecord> SearchByUsername(
            List<LoginRecord> records, string username)
        {
            List<LoginRecord> results = new();
            foreach (LoginRecord record in records)
            {
                if (string.Equals(record.Username, username,
                    StringComparison.OrdinalIgnoreCase))
                {
                    results.Add(record);
                }
            }
            return results;
        }
        public List<LoginRecord> SearchByIp(
            List<LoginRecord> records, string ipAddress)
        {
            List<LoginRecord> results = new();

            foreach (LoginRecord record in records)
            {
                if (string.Equals(record.IpAddress, ipAddress,
                    StringComparison.OrdinalIgnoreCase))
                {
                    results.Add(record);
                }
            }
            return results;
        }
    }
}