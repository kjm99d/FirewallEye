using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FirewallEye.Models;

namespace FirewallEye.Services
{
    /// <summary>
    /// 방화벽 서비스 인터페이스
    /// </summary>
    public interface IFirewallService
    {
        /// <summary>
        /// 모든 방화벽 규칙 가져오기
        /// </summary>
        Task<List<FirewallRule>> GetAllRulesAsync();

        /// <summary>
        /// 특정 포트와 관련된 규칙 가져오기
        /// </summary>
        Task<List<FirewallRule>> GetRulesByPortAsync(int port);

        /// <summary>
        /// 규칙 활성화/비활성화
        /// </summary>
        Task<bool> SetRuleEnabledAsync(string ruleName, bool enabled);

        /// <summary>
        /// 규칙 삭제
        /// </summary>
        Task<bool> DeleteRuleAsync(string ruleName);

        /// <summary>
        /// 새 규칙 생성
        /// </summary>
        Task<bool> CreateRuleAsync(FirewallRule rule);

        /// <summary>
        /// 규칙 수정
        /// </summary>
        Task<bool> UpdateRuleAsync(string originalName, FirewallRule rule);

        /// <summary>
        /// 방화벽 활성화 상태 확인
        /// </summary>
        bool IsFirewallEnabled();

        /// <summary>
        /// 프로필별 방화벽 상태 확인
        /// </summary>
        bool IsProfileEnabled(NetworkProfile profile);

        /// <summary>
        /// 관리자 권한 확인
        /// </summary>
        bool IsAdministrator();
    }
}
