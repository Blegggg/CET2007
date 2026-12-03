using LoginSecurityMonitor.Models;
using System.Collections.Generic;

namespace LoginSecurityMonitor.Interfaces
{
    public interface ISecurityPolicy
    {
        string PolicyName { get; }

        List<SecurityFlag> Analyse(List<LoginRecord> records);
    }
}