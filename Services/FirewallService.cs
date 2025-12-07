using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Threading.Tasks;
using FirewallEye.Models;

namespace FirewallEye.Services
{
    /// <summary>
    /// Windows 방화벽 API를 사용한 서비스 구현
    /// </summary>
    public class FirewallService : IFirewallService
    {
        private readonly dynamic _firewallPolicy;

        // 상수 정의
        private const int NET_FW_RULE_DIR_IN = 1;
        private const int NET_FW_RULE_DIR_OUT = 2;
        private const int NET_FW_ACTION_BLOCK = 0;
        private const int NET_FW_ACTION_ALLOW = 1;
        private const int NET_FW_PROFILE2_DOMAIN = 1;
        private const int NET_FW_PROFILE2_PRIVATE = 2;
        private const int NET_FW_PROFILE2_PUBLIC = 4;

        public FirewallService()
        {
            try
            {
                Type policyType = Type.GetTypeFromProgID("HNetCfg.FwPolicy2");
                _firewallPolicy = Activator.CreateInstance(policyType);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Windows 방화벽 서비스에 접근할 수 없습니다.", ex);
            }
        }

        public Task<List<FirewallRule>> GetAllRulesAsync()
        {
            return Task.Run(() =>
            {
                var rules = new List<FirewallRule>();

                try
                {
                    foreach (dynamic fwRule in _firewallPolicy.Rules)
                    {
                        try
                        {
                            var rule = ConvertToFirewallRule(fwRule);
                            if (rule != null)
                            {
                                rules.Add(rule);
                            }
                        }
                        catch
                        {
                            // 개별 규칙 변환 실패 시 건너뛰기
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"규칙 목록 가져오기 실패: {ex.Message}");
                }

                return rules;
            });
        }

        public Task<List<FirewallRule>> GetRulesByPortAsync(int port)
        {
            return Task.Run(async () =>
            {
                var allRules = await GetAllRulesAsync();
                var portString = port.ToString();

                return allRules.Where(r =>
                {
                    if (string.IsNullOrEmpty(r.LocalPorts)) return false;
                    if (r.LocalPorts == "*") return true;

                    // 포트 범위 또는 개별 포트 체크
                    var ports = r.LocalPorts.Split(',');
                    foreach (var p in ports)
                    {
                        var trimmed = p.Trim();
                        if (trimmed == portString) return true;

                        // 범위 체크 (예: 1000-2000)
                        if (trimmed.Contains("-"))
                        {
                            var range = trimmed.Split('-');
                            if (range.Length == 2 &&
                                int.TryParse(range[0], out int start) &&
                                int.TryParse(range[1], out int end))
                            {
                                if (port >= start && port <= end) return true;
                            }
                        }
                    }
                    return false;
                }).ToList();
            });
        }

        public Task<bool> SetRuleEnabledAsync(string ruleName, bool enabled)
        {
            return Task.Run(() =>
            {
                try
                {
                    foreach (dynamic rule in _firewallPolicy.Rules)
                    {
                        if (rule.Name == ruleName)
                        {
                            rule.Enabled = enabled;
                            return true;
                        }
                    }
                    return false;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"규칙 상태 변경 실패: {ex.Message}");
                    return false;
                }
            });
        }

        public Task<bool> DeleteRuleAsync(string ruleName)
        {
            return Task.Run(() =>
            {
                try
                {
                    _firewallPolicy.Rules.Remove(ruleName);
                    return true;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"규칙 삭제 실패: {ex.Message}");
                    return false;
                }
            });
        }

        public Task<bool> CreateRuleAsync(FirewallRule rule)
        {
            return Task.Run(() =>
            {
                try
                {
                    Type ruleType = Type.GetTypeFromProgID("HNetCfg.FwRule");
                    dynamic fwRule = Activator.CreateInstance(ruleType);

                    fwRule.Name = rule.Name;
                    fwRule.Description = rule.Description ?? "";
                    fwRule.Enabled = rule.Enabled;
                    fwRule.Direction = rule.Direction == RuleDirection.Inbound
                        ? NET_FW_RULE_DIR_IN
                        : NET_FW_RULE_DIR_OUT;
                    fwRule.Action = rule.Action == RuleAction.Allow
                        ? NET_FW_ACTION_ALLOW
                        : NET_FW_ACTION_BLOCK;
                    fwRule.Protocol = (int)rule.Protocol;

                    if (!string.IsNullOrEmpty(rule.LocalPorts) && rule.LocalPorts != "*" &&
                        (rule.Protocol == ProtocolType.TCP || rule.Protocol == ProtocolType.UDP))
                    {
                        fwRule.LocalPorts = rule.LocalPorts;
                    }

                    if (!string.IsNullOrEmpty(rule.RemotePorts) && rule.RemotePorts != "*" &&
                        (rule.Protocol == ProtocolType.TCP || rule.Protocol == ProtocolType.UDP))
                    {
                        fwRule.RemotePorts = rule.RemotePorts;
                    }

                    if (!string.IsNullOrEmpty(rule.LocalAddresses) && rule.LocalAddresses != "*")
                    {
                        fwRule.LocalAddresses = rule.LocalAddresses;
                    }

                    if (!string.IsNullOrEmpty(rule.RemoteAddresses) && rule.RemoteAddresses != "*")
                    {
                        fwRule.RemoteAddresses = rule.RemoteAddresses;
                    }

                    fwRule.Profiles = (int)rule.Profiles;

                    if (!string.IsNullOrEmpty(rule.ApplicationName) && rule.ApplicationName != "*")
                    {
                        fwRule.ApplicationName = rule.ApplicationName;
                    }

                    _firewallPolicy.Rules.Add(fwRule);
                    return true;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"규칙 생성 실패: {ex.Message}");
                    return false;
                }
            });
        }

        public Task<bool> UpdateRuleAsync(string originalName, FirewallRule rule)
        {
            return Task.Run(async () =>
            {
                try
                {
                    // 기존 규칙 삭제 후 새로 생성
                    await DeleteRuleAsync(originalName);
                    return await CreateRuleAsync(rule);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"규칙 수정 실패: {ex.Message}");
                    return false;
                }
            });
        }

        public bool IsFirewallEnabled()
        {
            try
            {
                return _firewallPolicy.FirewallEnabled[NET_FW_PROFILE2_DOMAIN] ||
                       _firewallPolicy.FirewallEnabled[NET_FW_PROFILE2_PRIVATE] ||
                       _firewallPolicy.FirewallEnabled[NET_FW_PROFILE2_PUBLIC];
            }
            catch
            {
                return false;
            }
        }

        public bool IsProfileEnabled(NetworkProfile profile)
        {
            try
            {
                switch (profile)
                {
                    case NetworkProfile.Domain:
                        return _firewallPolicy.FirewallEnabled[NET_FW_PROFILE2_DOMAIN];
                    case NetworkProfile.Private:
                        return _firewallPolicy.FirewallEnabled[NET_FW_PROFILE2_PRIVATE];
                    case NetworkProfile.Public:
                        return _firewallPolicy.FirewallEnabled[NET_FW_PROFILE2_PUBLIC];
                    default:
                        return false;
                }
            }
            catch
            {
                return false;
            }
        }

        public bool IsAdministrator()
        {
            try
            {
                using (WindowsIdentity identity = WindowsIdentity.GetCurrent())
                {
                    WindowsPrincipal principal = new WindowsPrincipal(identity);
                    return principal.IsInRole(WindowsBuiltInRole.Administrator);
                }
            }
            catch
            {
                return false;
            }
        }

        private FirewallRule ConvertToFirewallRule(dynamic fwRule)
        {
            try
            {
                var rule = new FirewallRule
                {
                    Name = fwRule.Name,
                    Description = fwRule.Description,
                    Enabled = fwRule.Enabled,
                    Direction = (int)fwRule.Direction == NET_FW_RULE_DIR_IN
                        ? RuleDirection.Inbound
                        : RuleDirection.Outbound,
                    Action = (int)fwRule.Action == NET_FW_ACTION_ALLOW
                        ? RuleAction.Allow
                        : RuleAction.Block,
                    Protocol = (ProtocolType)(int)fwRule.Protocol,
                    Profiles = (NetworkProfile)(int)fwRule.Profiles,
                    ApplicationName = fwRule.ApplicationName,
                    ServiceName = fwRule.serviceName,
                    Grouping = fwRule.Grouping
                };

                // 포트 정보는 TCP/UDP에서만 유효
                int protocol = (int)fwRule.Protocol;
                if (protocol == 6 || protocol == 17) // TCP or UDP
                {
                    try { rule.LocalPorts = fwRule.LocalPorts; } catch { rule.LocalPorts = "*"; }
                    try { rule.RemotePorts = fwRule.RemotePorts; } catch { rule.RemotePorts = "*"; }
                }

                try { rule.LocalAddresses = fwRule.LocalAddresses; } catch { rule.LocalAddresses = "*"; }
                try { rule.RemoteAddresses = fwRule.RemoteAddresses; } catch { rule.RemoteAddresses = "*"; }

                // 위험도 분석
                AnalyzeRisk(rule);

                return rule;
            }
            catch
            {
                return null;
            }
        }

        private void AnalyzeRisk(FirewallRule rule)
        {
            var reasons = new List<string>();
            int riskScore = 0;

            // 인바운드 허용 규칙만 분석
            if (rule.Direction == RuleDirection.Inbound && rule.Action == RuleAction.Allow && rule.Enabled)
            {
                // 모든 IP 허용 체크
                if (string.IsNullOrEmpty(rule.RemoteAddresses) || rule.RemoteAddresses == "*")
                {
                    riskScore += 20;
                    reasons.Add("모든 IP에서 접근 허용");
                }

                // 위험 포트 체크
                if (!string.IsNullOrEmpty(rule.LocalPorts))
                {
                    var dangerousPorts = new[] { "3389", "445", "139", "135", "23", "4444", "5985", "5986" };
                    foreach (var dp in dangerousPorts)
                    {
                        if (rule.LocalPorts.Contains(dp))
                        {
                            riskScore += 30;
                            reasons.Add($"위험 포트 사용 ({dp})");
                            break;
                        }
                    }
                }

                // 모든 포트 허용 체크
                if (rule.LocalPorts == "*")
                {
                    riskScore += 40;
                    reasons.Add("모든 포트 허용");
                }

                // 프로그램 미지정 체크
                if (string.IsNullOrEmpty(rule.ApplicationName) || rule.ApplicationName == "*")
                {
                    riskScore += 10;
                    reasons.Add("특정 프로그램 미지정");
                }

                // 공용 프로필 체크
                if ((rule.Profiles & NetworkProfile.Public) != 0)
                {
                    riskScore += 15;
                    reasons.Add("공용 네트워크에서 허용");
                }

                // Temp 폴더 프로그램 체크
                if (!string.IsNullOrEmpty(rule.ApplicationName) &&
                    (rule.ApplicationName.ToLower().Contains("\\temp\\") ||
                     rule.ApplicationName.ToLower().Contains("\\tmp\\")))
                {
                    riskScore += 50;
                    reasons.Add("임시 폴더의 프로그램");
                }
            }

            // 위험도 수준 결정
            if (riskScore >= 80)
                rule.RiskLevel = RiskLevel.Critical;
            else if (riskScore >= 60)
                rule.RiskLevel = RiskLevel.High;
            else if (riskScore >= 40)
                rule.RiskLevel = RiskLevel.Medium;
            else if (riskScore >= 20)
                rule.RiskLevel = RiskLevel.Low;
            else
                rule.RiskLevel = RiskLevel.Normal;

            rule.RiskReasons = reasons;
        }
    }
}
