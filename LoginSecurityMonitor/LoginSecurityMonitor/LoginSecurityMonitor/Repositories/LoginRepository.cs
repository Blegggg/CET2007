using System.Text.Json;
using System.Net;
using LoginSecurityMonitor.Interfaces;
using LoginSecurityMonitor.Models;

namespace LoginSecurityMonitor.Repositories
{
    public class LoginRepository : IRepository<LoginRecord>
    {
        private readonly string filePath;

        public LoginRepository(string filePath)
        {
            this.filePath = filePath;
        }

        public List<LoginRecord> Load()
        {
            string json = File.ReadAllText(filePath);
            List<LoginRecord> records =
                JsonSerializer.Deserialize<List<LoginRecord>>(json)
                ?? throw new InvalidDataException("No login data found.");
            ValidateRecords(records);
            return records;
        }

        public void Save(List<LoginRecord> records)
        {
            ValidateRecords(records);
            JsonSerializerOptions options = new()
            {
                WriteIndented = true
            };
            string json = JsonSerializer.Serialize(records, options);
            File.WriteAllText(filePath, json);
        }
        private void ValidateRecords(List<LoginRecord> records)
        {
            HashSet<int> recordIds = new();
            foreach (LoginRecord record in records)
            {
                if (record == null ||
                    record.RecordId <= 0 ||
                    string.IsNullOrWhiteSpace(record.Username) ||
                    record.LoginTime == default ||
                    !IPAddress.TryParse(record.IpAddress, out _))
                {
                    throw new InvalidDataException(
                        "An invalid login record was detected.");
                }
                if (!recordIds.Add(record.RecordId))
                {
                    throw new InvalidDataException(
                        "Duplicate login record ID detected.");
                }
            }
        }
    }
}