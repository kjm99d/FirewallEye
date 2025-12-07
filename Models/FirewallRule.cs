using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace FirewallEye.Models
{
    /// <summary>
    /// 방화벽 규칙의 방향
    /// </summary>
    public enum RuleDirection
    {
        [Description("인바운드")]
        Inbound = 1,
        [Description("아웃바운드")]
        Outbound = 2
    }

    /// <summary>
    /// 방화벽 규칙의 동작
    /// </summary>
    public enum RuleAction
    {
        [Description("허용")]
        Allow = 1,
        [Description("차단")]
        Block = 0
    }

    /// <summary>
    /// 프로토콜 유형
    /// </summary>
    public enum ProtocolType
    {
        [Description("모두")]
        Any = 256,
        [Description("TCP")]
        TCP = 6,
        [Description("UDP")]
        UDP = 17,
        [Description("ICMPv4")]
        ICMPv4 = 1,
        [Description("ICMPv6")]
        ICMPv6 = 58
    }

    /// <summary>
    /// 네트워크 프로필
    /// </summary>
    [Flags]
    public enum NetworkProfile
    {
        [Description("도메인")]
        Domain = 1,
        [Description("개인")]
        Private = 2,
        [Description("공용")]
        Public = 4,
        All = Domain | Private | Public
    }

    /// <summary>
    /// 보안 위험 수준
    /// </summary>
    public enum RiskLevel
    {
        [Description("정상")]
        Normal,
        [Description("주의")]
        Low,
        [Description("경고")]
        Medium,
        [Description("심각")]
        High,
        [Description("위험")]
        Critical
    }

    /// <summary>
    /// 방화벽 규칙을 나타내는 모델 클래스
    /// </summary>
    public class FirewallRule : INotifyPropertyChanged
    {
        private string _name;
        private string _description;
        private bool _enabled;
        private RuleDirection _direction;
        private RuleAction _action;
        private ProtocolType _protocol;
        private string _localPorts;
        private string _remotePorts;
        private string _localAddresses;
        private string _remoteAddresses;
        private NetworkProfile _profiles;
        private string _applicationName;
        private string _serviceName;
        private string _grouping;
        private bool _isSelected;
        private RiskLevel _riskLevel;
        private List<string> _riskReasons;

        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }

        public string Description
        {
            get => _description;
            set { _description = value; OnPropertyChanged(); }
        }

        public bool Enabled
        {
            get => _enabled;
            set { _enabled = value; OnPropertyChanged(); OnPropertyChanged(nameof(StatusText)); }
        }

        public string StatusText => Enabled ? "활성화" : "비활성화";

        public RuleDirection Direction
        {
            get => _direction;
            set { _direction = value; OnPropertyChanged(); OnPropertyChanged(nameof(DirectionText)); }
        }

        public string DirectionText => Direction == RuleDirection.Inbound ? "인바운드" : "아웃바운드";

        public RuleAction Action
        {
            get => _action;
            set { _action = value; OnPropertyChanged(); OnPropertyChanged(nameof(ActionText)); }
        }

        public string ActionText => Action == RuleAction.Allow ? "허용" : "차단";

        public ProtocolType Protocol
        {
            get => _protocol;
            set { _protocol = value; OnPropertyChanged(); OnPropertyChanged(nameof(ProtocolText)); }
        }

        public string ProtocolText
        {
            get
            {
                switch (Protocol)
                {
                    case ProtocolType.TCP: return "TCP";
                    case ProtocolType.UDP: return "UDP";
                    case ProtocolType.ICMPv4: return "ICMPv4";
                    case ProtocolType.ICMPv6: return "ICMPv6";
                    case ProtocolType.Any: return "모두";
                    default: return Protocol.ToString();
                }
            }
        }

        public string LocalPorts
        {
            get => _localPorts;
            set { _localPorts = value; OnPropertyChanged(); OnPropertyChanged(nameof(PortDisplay)); }
        }

        public string RemotePorts
        {
            get => _remotePorts;
            set { _remotePorts = value; OnPropertyChanged(); }
        }

        public string PortDisplay
        {
            get
            {
                if (string.IsNullOrEmpty(LocalPorts) || LocalPorts == "*")
                    return "모든 포트";
                return LocalPorts;
            }
        }

        public string LocalAddresses
        {
            get => _localAddresses;
            set { _localAddresses = value; OnPropertyChanged(); }
        }

        public string RemoteAddresses
        {
            get => _remoteAddresses;
            set { _remoteAddresses = value; OnPropertyChanged(); OnPropertyChanged(nameof(RemoteAddressDisplay)); OnPropertyChanged(nameof(IsRemoteRestricted)); }
        }

        public string RemoteAddressDisplay
        {
            get
            {
                if (string.IsNullOrEmpty(RemoteAddresses) || RemoteAddresses == "*")
                    return "모든 IP";
                if (RemoteAddresses.Length > 30)
                    return RemoteAddresses.Substring(0, 27) + "...";
                return RemoteAddresses;
            }
        }

        public bool IsRemoteRestricted => !string.IsNullOrEmpty(RemoteAddresses) && RemoteAddresses != "*";

        public NetworkProfile Profiles
        {
            get => _profiles;
            set { _profiles = value; OnPropertyChanged(); OnPropertyChanged(nameof(ProfilesText)); }
        }

        public string ProfilesText
        {
            get
            {
                var profiles = new List<string>();
                if ((Profiles & NetworkProfile.Domain) != 0) profiles.Add("도메인");
                if ((Profiles & NetworkProfile.Private) != 0) profiles.Add("개인");
                if ((Profiles & NetworkProfile.Public) != 0) profiles.Add("공용");
                return profiles.Count > 0 ? string.Join(", ", profiles) : "없음";
            }
        }

        public string ApplicationName
        {
            get => _applicationName;
            set { _applicationName = value; OnPropertyChanged(); OnPropertyChanged(nameof(ApplicationDisplay)); }
        }

        public string ApplicationDisplay
        {
            get
            {
                if (string.IsNullOrEmpty(ApplicationName) || ApplicationName == "*")
                    return "모든 프로그램";
                // 경로에서 파일명만 추출
                var parts = ApplicationName.Split('\\');
                return parts[parts.Length - 1];
            }
        }

        public string ServiceName
        {
            get => _serviceName;
            set { _serviceName = value; OnPropertyChanged(); }
        }

        public string Grouping
        {
            get => _grouping;
            set { _grouping = value; OnPropertyChanged(); }
        }

        public bool IsSelected
        {
            get => _isSelected;
            set { _isSelected = value; OnPropertyChanged(); }
        }

        public RiskLevel RiskLevel
        {
            get => _riskLevel;
            set { _riskLevel = value; OnPropertyChanged(); OnPropertyChanged(nameof(RiskLevelText)); }
        }

        public string RiskLevelText
        {
            get
            {
                switch (RiskLevel)
                {
                    case RiskLevel.Critical: return "위험";
                    case RiskLevel.High: return "심각";
                    case RiskLevel.Medium: return "경고";
                    case RiskLevel.Low: return "주의";
                    default: return "정상";
                }
            }
        }

        public List<string> RiskReasons
        {
            get => _riskReasons ?? (_riskReasons = new List<string>());
            set { _riskReasons = value; OnPropertyChanged(); }
        }

        public DateTime? CreatedDate { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public FirewallRule Clone()
        {
            return new FirewallRule
            {
                Name = this.Name,
                Description = this.Description,
                Enabled = this.Enabled,
                Direction = this.Direction,
                Action = this.Action,
                Protocol = this.Protocol,
                LocalPorts = this.LocalPorts,
                RemotePorts = this.RemotePorts,
                LocalAddresses = this.LocalAddresses,
                RemoteAddresses = this.RemoteAddresses,
                Profiles = this.Profiles,
                ApplicationName = this.ApplicationName,
                ServiceName = this.ServiceName,
                Grouping = this.Grouping,
                RiskLevel = this.RiskLevel,
                RiskReasons = new List<string>(this.RiskReasons),
                CreatedDate = this.CreatedDate
            };
        }
    }
}
