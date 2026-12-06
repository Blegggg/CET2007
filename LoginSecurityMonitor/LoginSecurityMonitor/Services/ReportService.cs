using LoginSecurityMonitor.Models;

namespace LoginSecurityMonitor.Services
{
    public class ReportService
    {
        private const int LineWidth = 60;

        public void DisplayReport(List<SecurityFlag> flags)
        {
            Console.WriteLine();
            Console.WriteLine(new string('=', LineWidth));
            Console.WriteLine("SECURITY REPORT");
            Console.WriteLine(new string('=', LineWidth));

            Console.WriteLine($"Total security flags: {flags.Count}");

            if (flags.Count == 0)
            {
                Console.WriteLine("No suspicious activity detected.");
                return;
            }

            for (int i = 0; i < flags.Count; i++)
            {
                SecurityFlag flag = flags[i];

                Console.WriteLine();
                Console.WriteLine($"Flag #{i + 1}");
                Console.WriteLine($"Policy: {Clean(flag.PolicyName)}");
                Console.WriteLine($"Reason: {Clean(flag.Reason)}");
                Console.WriteLine($"Detected: {flag.DetectionTime:u}");
                Console.WriteLine("Related login records:");

                DisplayRecords(flag.RelatedRecords);

                Console.WriteLine(new string('-', LineWidth));
            }
        }
        public void DisplayRecords(List<LoginRecord> records)
        {
            if (records.Count == 0)
            {
                Console.WriteLine("No matching records found.");
                return;
            }
            Console.WriteLine();
            Console.WriteLine(
                $"{"ID",-5} {"Username",-15} {"Login Time",-22} " +
                $"{"IP Address",-18} {"Status",-10}");
            Console.WriteLine(new string('-', LineWidth + 15));

            foreach (LoginRecord record in records)
            {
                string status = record.IsSuccessful ? "Success" : "Failed";

                Console.WriteLine(
                    $"{record.RecordId,-5} " +
                    $"{Clean(record.Username),-15} " +
                    $"{record.LoginTime,-22:yyyy-MM-dd HH:mm:ss} " +
                    $"{Clean(record.IpAddress),-18} " +
                    $"{status,-10}");
            }

            Console.WriteLine();
            Console.WriteLine($"Records displayed: {records.Count}");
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