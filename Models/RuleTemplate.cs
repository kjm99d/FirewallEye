using System.Collections.Generic;

namespace FirewallEye.Models
{
    /// <summary>
    /// 규칙 템플릿 카테고리
    /// </summary>
    public enum TemplateCategory
    {
        WebServer,
        Database,
        GameServer,
        Development,
        RemoteAccess,
        FileSharing,
        Custom
    }

    /// <summary>
    /// 규칙 생성을 위한 템플릿
    /// </summary>
    public class RuleTemplate
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Icon { get; set; }
        public TemplateCategory Category { get; set; }
        public List<PortConfig> DefaultPorts { get; set; } = new List<PortConfig>();
        public NetworkProfile RecommendedProfiles { get; set; }
        public bool RecommendIpRestriction { get; set; }
        public string SecurityTip { get; set; }
    }

    /// <summary>
    /// 포트 설정
    /// </summary>
    public class PortConfig
    {
        public int Port { get; set; }
        public ProtocolType Protocol { get; set; }
        public string Description { get; set; }
        public bool IsOptional { get; set; }
    }

    /// <summary>
    /// 미리 정의된 템플릿 목록
    /// </summary>
    public static class RuleTemplates
    {
        public static List<RuleTemplate> GetAllTemplates()
        {
            return new List<RuleTemplate>
            {
                new RuleTemplate
                {
                    Name = "웹 서버",
                    Description = "HTTP/HTTPS 웹 서버",
                    Icon = "🌐",
                    Category = TemplateCategory.WebServer,
                    DefaultPorts = new List<PortConfig>
                    {
                        new PortConfig { Port = 80, Protocol = ProtocolType.TCP, Description = "HTTP" },
                        new PortConfig { Port = 443, Protocol = ProtocolType.TCP, Description = "HTTPS" }
                    },
                    RecommendedProfiles = NetworkProfile.All,
                    RecommendIpRestriction = false,
                    SecurityTip = "공개 웹 서버의 경우 WAF 사용을 권장합니다."
                },
                new RuleTemplate
                {
                    Name = "RDP 보안",
                    Description = "원격 데스크톱 보안 설정",
                    Icon = "🖥️",
                    Category = TemplateCategory.RemoteAccess,
                    DefaultPorts = new List<PortConfig>
                    {
                        new PortConfig { Port = 3389, Protocol = ProtocolType.TCP, Description = "RDP" },
                        new PortConfig { Port = 3389, Protocol = ProtocolType.UDP, Description = "RDP UDP" }
                    },
                    RecommendedProfiles = NetworkProfile.Domain | NetworkProfile.Private,
                    RecommendIpRestriction = true,
                    SecurityTip = "RDP는 반드시 특정 IP로 제한하거나 VPN을 사용하세요."
                },
                new RuleTemplate
                {
                    Name = "개발 서버",
                    Description = "로컬 개발 서버",
                    Icon = "⚙️",
                    Category = TemplateCategory.Development,
                    DefaultPorts = new List<PortConfig>
                    {
                        new PortConfig { Port = 3000, Protocol = ProtocolType.TCP, Description = "Node.js/React" },
                        new PortConfig { Port = 5000, Protocol = ProtocolType.TCP, Description = "ASP.NET" },
                        new PortConfig { Port = 8080, Protocol = ProtocolType.TCP, Description = "일반 개발 서버" }
                    },
                    RecommendedProfiles = NetworkProfile.Private,
                    RecommendIpRestriction = true,
                    SecurityTip = "개발 서버는 신뢰할 수 있는 네트워크에서만 열어두세요."
                },
                new RuleTemplate
                {
                    Name = "Minecraft",
                    Description = "마인크래프트 서버",
                    Icon = "⛏️",
                    Category = TemplateCategory.GameServer,
                    DefaultPorts = new List<PortConfig>
                    {
                        new PortConfig { Port = 25565, Protocol = ProtocolType.TCP, Description = "게임 포트" },
                        new PortConfig { Port = 25565, Protocol = ProtocolType.UDP, Description = "쿼리 포트" },
                        new PortConfig { Port = 25575, Protocol = ProtocolType.TCP, Description = "RCON", IsOptional = true }
                    },
                    RecommendedProfiles = NetworkProfile.Private,
                    RecommendIpRestriction = true,
                    SecurityTip = "RCON 포트는 관리자 IP로만 제한하세요."
                },
                new RuleTemplate
                {
                    Name = "SQL Server",
                    Description = "Microsoft SQL Server",
                    Icon = "🗄️",
                    Category = TemplateCategory.Database,
                    DefaultPorts = new List<PortConfig>
                    {
                        new PortConfig { Port = 1433, Protocol = ProtocolType.TCP, Description = "SQL Server" },
                        new PortConfig { Port = 1434, Protocol = ProtocolType.UDP, Description = "SQL Browser", IsOptional = true }
                    },
                    RecommendedProfiles = NetworkProfile.Domain | NetworkProfile.Private,
                    RecommendIpRestriction = true,
                    SecurityTip = "데이터베이스는 반드시 특정 IP로 제한하세요."
                },
                new RuleTemplate
                {
                    Name = "FTP 서버",
                    Description = "FTP 파일 서버",
                    Icon = "📁",
                    Category = TemplateCategory.FileSharing,
                    DefaultPorts = new List<PortConfig>
                    {
                        new PortConfig { Port = 21, Protocol = ProtocolType.TCP, Description = "FTP 제어" },
                        new PortConfig { Port = 20, Protocol = ProtocolType.TCP, Description = "FTP 데이터" }
                    },
                    RecommendedProfiles = NetworkProfile.Private,
                    RecommendIpRestriction = true,
                    SecurityTip = "가능하면 SFTP(22) 사용을 권장합니다."
                }
            };
        }
    }
}
