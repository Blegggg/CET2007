using LoginSecurityMonitor.Models;

namespace LoginSecurityMonitor.Services
{
    public class SortService
    {
        public List<LoginRecord> SortByUsername(
            List<LoginRecord> records)
        {
            return InsertionSort(records, (a, b) =>
                string.Compare(a.Username, b.Username,
                    StringComparison.OrdinalIgnoreCase));
        }

        public List<LoginRecord> SortByDate(
            List<LoginRecord> records)
        {
            return InsertionSort(records, (a, b) =>
                a.LoginTime.CompareTo(b.LoginTime));
        }

        public List<LoginRecord> SortByFailedAttempts(
            List<LoginRecord> records)
        {
            Dictionary<string, int> failureCounts =
                new(StringComparer.OrdinalIgnoreCase);
            foreach (LoginRecord record in records)
            {
                if (!failureCounts.ContainsKey(record.Username))
                {
                    failureCounts[record.Username] = 0;
                }
                if (!record.IsSuccessful)
                {
                    failureCounts[record.Username]++;
                }
            }
            return InsertionSort(records, (a, b) =>
                failureCounts[b.Username].CompareTo(
                    failureCounts[a.Username]));
        }

        private List<LoginRecord> InsertionSort(
            List<LoginRecord> records,
            Comparison<LoginRecord> comparison)
        {
            List<LoginRecord> sorted = new(records);
            for (int i = 1; i < sorted.Count; i++)
            {
                LoginRecord current = sorted[i];
                int j = i - 1;
                while (j >= 0 &&
                    comparison(sorted[j], current) > 0)
                {
                    sorted[j + 1] = sorted[j];
                    j--;
                }
                sorted[j + 1] = current;
            }
            return sorted;
        }
    }
}