using LoginSecurityMonitor.Models;

namespace LoginSecurityMonitor.Policies
{
    public class SuspiciousIpPolicy : SecurityPolicy
    {
        public override string PolicyName => "Excessive IP Activity";

        private const int AttemptThreshold = 10;

        public override List<SecurityFlag> Analyse(
            List<LoginRecord> records)
        {
            List<SecurityFlag> flags = new();

            var ipGroups = records.GroupBy(record => record.IpAddress);

            foreach (var ip in ipGroups)
            {
                if (ip.Count() > AttemptThreshold)
                {
                    flags.Add(CreateFlag(
                        $"IP address {ip.Key} generated " +
                        $"{ip.Count()} login attempts.",
                        ip.ToList()));
                }
            }

            return flags;
        }
    }
}