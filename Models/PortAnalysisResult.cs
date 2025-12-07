using System.Collections.Generic;

namespace FirewallEye.Models
{
    /// <summary>
    /// 포트 분석 결과
    /// </summary>
    public class PortAnalysisResult
    {
        public int Port { get; set; }
        public string PortDescription { get; set; }
        public List<FirewallRule> RelatedRules { get; set; } = new List<FirewallRule>();
        public bool HasConflict { get; set; }
        public bool HasSecurityRisk { get; set; }
        public List<string> Warnings { get; set; } = new List<string>();
        public string OverallStatus { get; set; }

        public int ActiveRuleCount => RelatedRules?.FindAll(r => r.Enabled)?.Count ?? 0;

        public bool IsWellKnownPort => Port <= 1024;

        public string GetCommonPortDescription()
        {
            switch (Port)
            {
                case 20: return "FTP 데이터";
                case 21: return "FTP 제어";
                case 22: return "SSH";
                case 23: return "Telnet";
                case 25: return "SMTP";
                case 53: return "DNS";
                case 80: return "HTTP";
                case 110: return "POP3";
                case 135: return "RPC";
                case 139: return "NetBIOS";
                case 143: return "IMAP";
                case 443: return "HTTPS";
                case 445: return "SMB";
                case 993: return "IMAPS";
                case 995: return "POP3S";
                case 1433: return "SQL Server";
                case 1521: return "Oracle";
                case 3306: return "MySQL";
                case 3389: return "원격 데스크톱 (RDP)";
                case 5432: return "PostgreSQL";
                case 5900: return "VNC";
                case 8080: return "HTTP 대체";
                case 25565: return "Minecraft";
                default: return Port < 1024 ? "시스템 포트" : "사용자 포트";
            }
        }

        public bool IsDangerousPort()
        {
            // 일반적으로 위험하다고 알려진 포트
            var dangerousPorts = new HashSet<int> 
            { 
                23,    // Telnet
                135,   // RPC
                137,   // NetBIOS Name
                138,   // NetBIOS Datagram
                139,   // NetBIOS Session
                445,   // SMB
                1433,  // SQL Server
                1434,  // SQL Server Browser
                3389,  // RDP
                4444,  // Metasploit default
                5985,  // WinRM HTTP
                5986   // WinRM HTTPS
            };
            return dangerousPorts.Contains(Port);
        }
    }
}
