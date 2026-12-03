using LoginSecurityMonitor.Interfaces;
using LoginSecurityMonitor.Models;
using System.Collections.Generic;

namespace LoginSecurityMonitor.Policies
{
    public abstract class SecurityPolicy : ISecurityPolicy
    {
        public abstract string PolicyName { get; }

        public abstract List<SecurityFlag> Analyse(
            List<LoginRecord> records);

        protected SecurityFlag CreateFlag(
            string reason, List<LoginRecord> records)
        {
            return new SecurityFlag
            {
                PolicyName = PolicyName,
                Reason = reason,
                RelatedRecords = new List<LoginRecord>(records)
            };
        }
    }
}