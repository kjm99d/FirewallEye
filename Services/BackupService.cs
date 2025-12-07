using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using FirewallEye.Models;

namespace FirewallEye.Services
{
    /// <summary>
    /// 백업 및 복원 서비스
    /// </summary>
    public class BackupService
    {
        private readonly JavaScriptSerializer _serializer;

        public BackupService()
        {
            _serializer = new JavaScriptSerializer
            {
                MaxJsonLength = int.MaxValue
            };
        }

        /// <summary>
        /// 규칙을 파일로 백업
        /// </summary>
        public async Task<bool> BackupRulesAsync(List<FirewallRule> rules, string filePath, string description = null)
        {
            return await Task.Run(() =>
            {
                try
                {
                    var backupData = new BackupData
                    {
                        CreatedAt = DateTime.Now,
                        ComputerName = Environment.MachineName,
                        Description = description ?? "FirewallEye 백업"
                    };

                    foreach (var rule in rules)
                    {
                        backupData.Rules.Add(FirewallRuleBackup.FromRule(rule));
                    }

                    string json = _serializer.Serialize(backupData);
                    File.WriteAllText(filePath, json, Encoding.UTF8);
                    return true;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"백업 실패: {ex.Message}");
                    return false;
                }
            });
        }

        /// <summary>
        /// 백업 파일에서 규칙 로드
        /// </summary>
        public async Task<BackupData> LoadBackupAsync(string filePath)
        {
            return await Task.Run(() =>
            {
                try
                {
                    string json = File.ReadAllText(filePath, Encoding.UTF8);
                    return _serializer.Deserialize<BackupData>(json);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"백업 로드 실패: {ex.Message}");
                    return null;
                }
            });
        }

        /// <summary>
        /// 백업 파일에서 규칙 복원
        /// </summary>
        public async Task<int> RestoreRulesAsync(BackupData backupData, IFirewallService firewallService, bool overwrite = false)
        {
            int successCount = 0;

            foreach (var ruleBackup in backupData.Rules)
            {
                try
                {
                    var rule = ruleBackup.ToRule();

                    if (overwrite)
                    {
                        // 기존 규칙 삭제 시도
                        await firewallService.DeleteRuleAsync(rule.Name);
                    }

                    bool created = await firewallService.CreateRuleAsync(rule);
                    if (created)
                    {
                        successCount++;
                    }
                }
                catch
                {
                    // 개별 규칙 복원 실패 시 계속 진행
                }
            }

            return successCount;
        }

        /// <summary>
        /// 백업 파일 검증
        /// </summary>
        public bool ValidateBackupFile(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                    return false;

                string json = File.ReadAllText(filePath, Encoding.UTF8);
                var data = _serializer.Deserialize<BackupData>(json);

                return data != null && data.Rules != null && data.Rules.Count > 0;
            }
            catch
            {
                return false;
            }
        }
    }
}
