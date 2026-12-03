using LoginSecurityMonitor.Interfaces;
using LoginSecurityMonitor.Models;

namespace LoginSecurityMonitor.Services
{
    public class LoginAnalyzer
    {
        private readonly List<ISecurityPolicy> policies;
        public LoginAnalyzer(IEnumerable<ISecurityPolicy> policies)
        {
            this.policies = new List<ISecurityPolicy>(policies);
        }
        public List <SecurityFlag> Analyse(List<LoginRecord> records)
        {
            List<SecurityFlag> results = new();
            foreach (ISecurityPolicy policy in policies)
            {
                results.AddRange(policy.Analyse(records));
            }
            return results;
        }
    }
}