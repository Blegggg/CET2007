using LoginSecurityMonitor.Models;

namespace LoginSecurityMonitor.Policies
{
    public class FailedLoginPolicy : SecurityPolicy
    {
        public override string PolicyName => "Multiple Failed Logins";
        private const int FailureThreshold = 3;
        public override List<SecurityFlag> Analyse(
            List<LoginRecord> records)
        {
            List<SecurityFlag> flags = new();
            var failedUsers = records
                .Where(record => !record.IsSuccessful)
                .GroupBy(record => record.Username,
                    StringComparer.OrdinalIgnoreCase);
            foreach (var user in failedUsers)
            {
                if (user.Count() >= FailureThreshold)
                {
                    flags.Add(CreateFlag(
                        $"{user.Key} has {user.Count()} failed login attempts.",
                        user.ToList()));
                }
            }

            return flags;
        }
    }
}