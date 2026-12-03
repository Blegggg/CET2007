using LoginSecurityMonitor.Models;

namespace LoginSecurityMonitor.Policies
{
    public class SuccessAfterFailuresPolicy : SecurityPolicy
    {
        public override string PolicyName => "Suspicious Successful Login";

        private const int FailureThreshold = 3;

        public override List<SecurityFlag> Analyse(
            List<LoginRecord> records)
        {
            List<SecurityFlag> flags = new();

            var users = records.GroupBy(
                record => record.Username,
                StringComparer.OrdinalIgnoreCase);

            foreach (var user in users)
            {
                List<LoginRecord> failures = new();

                foreach (var record in user.OrderBy(r => r.LoginTime))
                {
                    if (!record.IsSuccessful)
                    {
                        failures.Add(record);
                    }
                    else
                    {
                        if (failures.Count >= FailureThreshold)
                        {
                            List<LoginRecord> relatedRecords = new(failures);
                            relatedRecords.Add(record);

                            flags.Add(CreateFlag(
                                $"{user.Key} logged in successfully after " +
                                $"{failures.Count} consecutive failures.",
                                relatedRecords));
                        }

                        failures.Clear();
                    }
                }
            }

            return flags;
        }
    }
}