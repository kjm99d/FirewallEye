using System;
using System.Collections.Generic;

namespace FirewallEye.Models
{
    /// <summary>
    /// 보안 점검 결과 항목의 심각도
    /// </summary>
    public enum SecurityIssueSeverity
    {
        Info,
        Low,
        Medium,
        High,
        Critical
    }

    /// <summary>
    /// 보안 점검에서 발견된 개별 이슈
    /// </summary>
    public class SecurityIssue
    {
        public SecurityIssueSeverity Severity { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Recommendation { get; set; }
        public FirewallRule RelatedRule { get; set; }
        public List<string> AffectedItems { get; set; } = new List<string>();

        public string SeverityText
        {
            get
            {
                switch (Severity)
                {
                    case SecurityIssueSeverity.Critical: return "심각";
                    case SecurityIssueSeverity.High: return "높음";
                    case SecurityIssueSeverity.Medium: return "경고";
                    case SecurityIssueSeverity.Low: return "주의";
                    default: return "정보";
                }
            }
        }

        public string SeverityIcon
        {
            get
            {
                switch (Severity)
                {
                    case SecurityIssueSeverity.Critical: return "🔴";
                    case SecurityIssueSeverity.High: return "🟠";
                    case SecurityIssueSeverity.Medium: return "🟡";
                    case SecurityIssueSeverity.Low: return "🔵";
                    default: return "⚪";
                }
            }
        }
    }

    /// <summary>
    /// 전체 보안 점검 결과
    /// </summary>
    public class SecurityCheckResult
    {
        public DateTime CheckTime { get; set; }
        public int TotalScore { get; set; } // 0-100
        public int TotalRules { get; set; }
        public int EnabledRules { get; set; }
        public int InboundAllowRules { get; set; }

        public int CriticalCount { get; set; }
        public int HighCount { get; set; }
        public int MediumCount { get; set; }
        public int LowCount { get; set; }
        public int NormalCount { get; set; }

        public List<SecurityIssue> Issues { get; set; } = new List<SecurityIssue>();

        public string ScoreGrade
        {
            get
            {
                if (TotalScore >= 90) return "우수";
                if (TotalScore >= 80) return "양호";
                if (TotalScore >= 70) return "주의";
                if (TotalScore >= 50) return "경고";
                return "위험";
            }
        }

        public string ScoreIcon
        {
            get
            {
                if (TotalScore >= 90) return "✅";
                if (TotalScore >= 80) return "🟢";
                if (TotalScore >= 70) return "🟡";
                if (TotalScore >= 50) return "🟠";
                return "🔴";
            }
        }

        public bool IsFirewallEnabled { get; set; }
        public bool IsDomainProfileEnabled { get; set; }
        public bool IsPrivateProfileEnabled { get; set; }
        public bool IsPublicProfileEnabled { get; set; }
    }
}
