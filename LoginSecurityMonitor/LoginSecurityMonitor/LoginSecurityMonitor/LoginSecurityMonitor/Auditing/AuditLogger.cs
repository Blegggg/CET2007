using System.Text;
using LoginSecurityMonitor.Models;

namespace LoginSecurityMonitor.Auditing
{
    public class AuditLogger
    {
        private static readonly object fileLock = new();

        private readonly string filePath;

        public AuditLogger(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("A log file path is required.");
            }

            this.filePath = Path.GetFullPath(filePath);

            string? folder = Path.GetDirectoryName(this.filePath);

            if (!string.IsNullOrEmpty(folder))
            {
                Directory.CreateDirectory(folder);
            }
        }

        public void LogAnalysis(int recordCount, IReadOnlyList<SecurityFlag> flags)
        {
            StringBuilder log = new();

            log.AppendLine(new string('=', 60));
            log.AppendLine($"Analysis time: {DateTime.UtcNow:u}");
            log.AppendLine($"Records analysed: {recordCount}");
            log.AppendLine($"Security flags: {flags.Count}");
            log.AppendLine();

            if (flags.Count == 0)
            {
                log.AppendLine("No suspicious activity detected.");
                log.AppendLine();
            }

            foreach (SecurityFlag flag in flags)
            {
                log.AppendLine($"Policy: {Clean(flag.PolicyName)}");
                log.AppendLine($"Reason: {Clean(flag.Reason)}");

                foreach (LoginRecord record in flag.RelatedRecords)
                {
                    log.AppendLine(
                        $"Record {record.RecordId}: " +
                        $"{Clean(record.Username)} | " +
                        $"{Clean(record.IpAddress)} | " +
                        $"{record.LoginTime:yyyy-MM-dd HH:mm:ss} | " +
                        $"{(record.IsSuccessful ? "Success" : "Failed")}");
                }

                log.AppendLine();
            }

            lock (fileLock)
            {
                File.AppendAllText(filePath, log.ToString());
            }
        }

        private static string Clean(string? text)
        {
            if (text == null)
            {
                return string.Empty;
            }

            return text.Replace('\r', ' ').Replace('\n', ' ');
        }
    }
}