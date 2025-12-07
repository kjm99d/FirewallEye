using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FirewallEye.Models;

namespace FirewallEye.Services
{
    /// <summary>
    /// 보안 점검 서비스
    /// </summary>
    public class SecurityCheckService
    {
        private readonly IFirewallService _firewallService;

        public SecurityCheckService(IFirewallService firewallService)
        {
            _firewallService = firewallService;
        }

        /// <summary>
        /// 전체 보안 점검 실행
        /// </summary>
        public async Task<SecurityCheckResult> PerformSecurityCheckAsync(List<FirewallRule> rules = null)
        {
            var result = new SecurityCheckResult
            {
                CheckTime = DateTime.Now,
                Issues = new List<SecurityIssue>()
            };

            // 규칙 목록이 없으면 가져오기
            if (rules == null)
            {
                rules = await _firewallService.GetAllRulesAsync();
            }

            result.TotalRules = rules.Count;
            result.EnabledRules = rules.Count(r => r.Enabled);
            result.InboundAllowRules = rules.Count(r => r.Direction == RuleDirection.Inbound &&
                                                         r.Action == RuleAction.Allow && r.Enabled);

            // 방화벽 상태 확인
            result.IsFirewallEnabled = _firewallService.IsFirewallEnabled();
            result.IsDomainProfileEnabled = _firewallService.IsProfileEnabled(NetworkProfile.Domain);
            result.IsPrivateProfileEnabled = _firewallService.IsProfileEnabled(NetworkProfile.Private);
            result.IsPublicProfileEnabled = _firewallService.IsProfileEnabled(NetworkProfile.Public);

            // 방화벽 비활성화 체크
            if (!result.IsFirewallEnabled)
            {
                result.Issues.Add(new SecurityIssue
                {
                    Severity = SecurityIssueSeverity.Critical,
                    Title = "방화벽 비활성화됨",
                    Description = "Windows 방화벽이 비활성화되어 있습니다.",
                    Recommendation = "즉시 방화벽을 활성화하세요."
                });
            }

            // 공용 프로필 비활성화 체크
            if (!result.IsPublicProfileEnabled)
            {
                result.Issues.Add(new SecurityIssue
                {
                    Severity = SecurityIssueSeverity.High,
                    Title = "공용 네트워크 프로필 비활성화",
                    Description = "공용 네트워크에서 방화벽이 비활성화되어 있습니다.",
                    Recommendation = "공용 네트워크 프로필의 방화벽을 활성화하세요."
                });
            }

            // 위험 규칙 분석
            await AnalyzeRulesAsync(rules, result);

            // 점수 계산
            CalculateScore(result);

            return result;
        }

        private Task AnalyzeRulesAsync(List<FirewallRule> rules, SecurityCheckResult result)
        {
            return Task.Run(() =>
            {
                foreach (var rule in rules.Where(r => r.Enabled))
                {
                    // 인바운드 허용 규칙만 분석
                    if (rule.Direction != RuleDirection.Inbound || rule.Action != RuleAction.Allow)
                        continue;

                    // RDP 전체 IP 노출 체크
                    if (!string.IsNullOrEmpty(rule.LocalPorts) && rule.LocalPorts.Contains("3389") &&
                        (string.IsNullOrEmpty(rule.RemoteAddresses) || rule.RemoteAddresses == "*"))
                    {
                        result.Issues.Add(new SecurityIssue
                        {
                            Severity = SecurityIssueSeverity.Critical,
                            Title = "RDP 포트 전체 IP 노출",
                            Description = $"'{rule.Name}' 규칙이 RDP 포트(3389)를 모든 IP에서 접근 허용합니다.",
                            Recommendation = "특정 IP로 제한하거나 VPN을 사용하세요.",
                            RelatedRule = rule
                        });
                    }

                    // SMB 포트 노출 체크
                    if (!string.IsNullOrEmpty(rule.LocalPorts) && 
                        (rule.LocalPorts.Contains("445") || rule.LocalPorts.Contains("139")) &&
                        (rule.Profiles & NetworkProfile.Public) != 0)
                    {
                        result.Issues.Add(new SecurityIssue
                        {
                            Severity = SecurityIssueSeverity.High,
                            Title = "SMB 포트 공용 네트워크 노출",
                            Description = $"'{rule.Name}' 규칙이 SMB 포트를 공용 네트워크에서 허용합니다.",
                            Recommendation = "공용 프로필에서 SMB 포트를 차단하세요.",
                            RelatedRule = rule
                        });
                    }

                    // 백도어 포트 체크
                    if (!string.IsNullOrEmpty(rule.LocalPorts))
                    {
                        var backdoorPorts = new[] { "4444", "5555", "6666", "7777", "8888", "9999" };
                        foreach (var port in backdoorPorts)
                        {
                            if (rule.LocalPorts.Contains(port))
                            {
                                result.Issues.Add(new SecurityIssue
                                {
                                    Severity = SecurityIssueSeverity.High,
                                    Title = $"의심스러운 포트 사용 ({port})",
                                    Description = $"'{rule.Name}' 규칙이 백도어에서 자주 사용되는 포트를 열고 있습니다.",
                                    Recommendation = "이 규칙이 정당한지 확인하고, 필요 없다면 삭제하세요.",
                                    RelatedRule = rule
                                });
                                break;
                            }
                        }
                    }

                    // Temp 폴더 프로그램 체크
                    if (!string.IsNullOrEmpty(rule.ApplicationName) &&
                        (rule.ApplicationName.ToLower().Contains("\\temp\\") ||
                         rule.ApplicationName.ToLower().Contains("\\tmp\\") ||
                         rule.ApplicationName.ToLower().Contains("\\appdata\\local\\temp\\")))
                    {
                        result.Issues.Add(new SecurityIssue
                        {
                            Severity = SecurityIssueSeverity.Critical,
                            Title = "임시 폴더 프로그램 규칙",
                            Description = $"'{rule.Name}' 규칙이 임시 폴더의 프로그램에 대한 것입니다.",
                            Recommendation = "이 규칙과 관련 프로그램을 검사하세요. 악성코드일 가능성이 높습니다.",
                            RelatedRule = rule
                        });
                    }

                    // 모든 포트 허용 체크
                    if (rule.LocalPorts == "*" &&
                        (string.IsNullOrEmpty(rule.RemoteAddresses) || rule.RemoteAddresses == "*"))
                    {
                        result.Issues.Add(new SecurityIssue
                        {
                            Severity = SecurityIssueSeverity.High,
                            Title = "모든 포트 허용 규칙",
                            Description = $"'{rule.Name}' 규칙이 모든 포트를 모든 IP에서 허용합니다.",
                            Recommendation = "필요한 포트만 지정하거나 IP를 제한하세요.",
                            RelatedRule = rule
                        });
                    }

                    // 프로그램 및 포트 미지정 체크
                    if ((string.IsNullOrEmpty(rule.ApplicationName) || rule.ApplicationName == "*") &&
                        (string.IsNullOrEmpty(rule.LocalPorts) || rule.LocalPorts == "*"))
                    {
                        result.Issues.Add(new SecurityIssue
                        {
                            Severity = SecurityIssueSeverity.Medium,
                            Title = "광범위한 허용 규칙",
                            Description = $"'{rule.Name}' 규칙이 프로그램과 포트 모두 지정하지 않았습니다.",
                            Recommendation = "특정 프로그램 또는 포트로 제한하세요.",
                            RelatedRule = rule
                        });
                    }
                }

                // 심각도별 카운트
                result.CriticalCount = result.Issues.Count(i => i.Severity == SecurityIssueSeverity.Critical);
                result.HighCount = result.Issues.Count(i => i.Severity == SecurityIssueSeverity.High);
                result.MediumCount = result.Issues.Count(i => i.Severity == SecurityIssueSeverity.Medium);
                result.LowCount = result.Issues.Count(i => i.Severity == SecurityIssueSeverity.Low);
                result.NormalCount = result.TotalRules - result.CriticalCount - result.HighCount -
                                    result.MediumCount - result.LowCount;
            });
        }

        private void CalculateScore(SecurityCheckResult result)
        {
            // 기본 점수 100점에서 감점
            int score = 100;

            // 방화벽 비활성화: -50점
            if (!result.IsFirewallEnabled)
                score -= 50;

            // 프로필 비활성화: -10점씩
            if (!result.IsDomainProfileEnabled)
                score -= 5;
            if (!result.IsPrivateProfileEnabled)
                score -= 5;
            if (!result.IsPublicProfileEnabled)
                score -= 15;

            // 이슈별 감점
            score -= result.CriticalCount * 15;
            score -= result.HighCount * 8;
            score -= result.MediumCount * 4;
            score -= result.LowCount * 2;

            result.TotalScore = Math.Max(0, Math.Min(100, score));
        }
    }
}
