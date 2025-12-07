using System;
using System.Collections.Generic;

namespace FirewallEye.Models
{
    /// <summary>
    /// 방화벽 규칙 백업 데이터
    /// </summary>
    public class BackupData
    {
        public string Version { get; set; } = "1.0";
        public DateTime CreatedAt { get; set; }
        public string ComputerName { get; set; }
        public string Description { get; set; }
        public int RuleCount => Rules?.Count ?? 0;
        public List<FirewallRuleBackup> Rules { get; set; } = new List<FirewallRuleBackup>();
    }

    /// <summary>
    /// 백업용 방화벽 규칙 데이터 (직렬화 가능)
    /// </summary>
    public class FirewallRuleBackup
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Enabled { get; set; }
        public int Direction { get; set; }
        public int Action { get; set; }
        public int Protocol { get; set; }
        public string LocalPorts { get; set; }
        public string RemotePorts { get; set; }
        public string LocalAddresses { get; set; }
        public string RemoteAddresses { get; set; }
        public int Profiles { get; set; }
        public string ApplicationName { get; set; }
        public string ServiceName { get; set; }
        public string Grouping { get; set; }

        public static FirewallRuleBackup FromRule(FirewallRule rule)
        {
            return new FirewallRuleBackup
            {
                Name = rule.Name,
                Description = rule.Description,
                Enabled = rule.Enabled,
                Direction = (int)rule.Direction,
                Action = (int)rule.Action,
                Protocol = (int)rule.Protocol,
                LocalPorts = rule.LocalPorts,
                RemotePorts = rule.RemotePorts,
                LocalAddresses = rule.LocalAddresses,
                RemoteAddresses = rule.RemoteAddresses,
                Profiles = (int)rule.Profiles,
                ApplicationName = rule.ApplicationName,
                ServiceName = rule.ServiceName,
                Grouping = rule.Grouping
            };
        }

        public FirewallRule ToRule()
        {
            return new FirewallRule
            {
                Name = Name,
                Description = Description,
                Enabled = Enabled,
                Direction = (RuleDirection)Direction,
                Action = (RuleAction)Action,
                Protocol = (ProtocolType)Protocol,
                LocalPorts = LocalPorts,
                RemotePorts = RemotePorts,
                LocalAddresses = LocalAddresses,
                RemoteAddresses = RemoteAddresses,
                Profiles = (NetworkProfile)Profiles,
                ApplicationName = ApplicationName,
                ServiceName = ServiceName,
                Grouping = Grouping
            };
        }
    }
}
