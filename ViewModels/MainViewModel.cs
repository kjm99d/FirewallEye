using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using FirewallEye.Helpers;
using FirewallEye.Models;
using FirewallEye.Services;
using Microsoft.Win32;

namespace FirewallEye.ViewModels
{
    /// <summary>
    /// 메인 윈도우 ViewModel
    /// </summary>
    public class MainViewModel : ViewModelBase
    {
        private readonly IFirewallService _firewallService;
        private readonly SecurityCheckService _securityCheckService;
        private readonly BackupService _backupService;

        private ObservableCollection<FirewallRule> _rules;
        private ICollectionView _rulesView;
        private FirewallRule _selectedRule;
        private string _searchText;
        private bool _isLoading;
        private string _statusMessage;
        private int _currentTabIndex;

        // 필터 옵션
        private bool _showInbound = true;
        private bool _showOutbound = true;
        private bool _showEnabled = true;
        private bool _showDisabled = true;
        private bool _showAllow = true;
        private bool _showBlock = true;

        // 포트 분석
        private string _portToAnalyze;
        private PortAnalysisResult _portAnalysisResult;
        private ObservableCollection<int> _recentPorts;

        // 보안 점검
        private SecurityCheckResult _securityCheckResult;
        private bool _isSecurityCheckRunning;

        public MainViewModel()
        {
            _firewallService = new FirewallService();
            _securityCheckService = new SecurityCheckService(_firewallService);
            _backupService = new BackupService();

            Rules = new ObservableCollection<FirewallRule>();
            RecentPorts = new ObservableCollection<int> { 3389, 80, 443, 22, 8080 };

            InitializeCommands();

            // 초기 데이터 로드
            _ = LoadRulesAsync();
        }

        #region Properties

        public ObservableCollection<FirewallRule> Rules
        {
            get => _rules;
            set
            {
                if (SetProperty(ref _rules, value))
                {
                    RulesView = CollectionViewSource.GetDefaultView(_rules);
                    RulesView.Filter = FilterRules;
                }
            }
        }

        public ICollectionView RulesView
        {
            get => _rulesView;
            set => SetProperty(ref _rulesView, value);
        }

        public FirewallRule SelectedRule
        {
            get => _selectedRule;
            set
            {
                SetProperty(ref _selectedRule, value);
                OnPropertyChanged(nameof(HasSelectedRule));
            }
        }

        public bool HasSelectedRule => SelectedRule != null;

        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                {
                    RulesView?.Refresh();
                }
            }
        }

        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public int CurrentTabIndex
        {
            get => _currentTabIndex;
            set => SetProperty(ref _currentTabIndex, value);
        }

        public bool IsAdministrator => _firewallService.IsAdministrator();

        #region Filter Properties

        public bool ShowInbound
        {
            get => _showInbound;
            set { SetProperty(ref _showInbound, value); RulesView?.Refresh(); }
        }

        public bool ShowOutbound
        {
            get => _showOutbound;
            set { SetProperty(ref _showOutbound, value); RulesView?.Refresh(); }
        }

        public bool ShowEnabled
        {
            get => _showEnabled;
            set { SetProperty(ref _showEnabled, value); RulesView?.Refresh(); }
        }

        public bool ShowDisabled
        {
            get => _showDisabled;
            set { SetProperty(ref _showDisabled, value); RulesView?.Refresh(); }
        }

        public bool ShowAllow
        {
            get => _showAllow;
            set { SetProperty(ref _showAllow, value); RulesView?.Refresh(); }
        }

        public bool ShowBlock
        {
            get => _showBlock;
            set { SetProperty(ref _showBlock, value); RulesView?.Refresh(); }
        }

        #endregion

        #region Port Analysis Properties

        public string PortToAnalyze
        {
            get => _portToAnalyze;
            set => SetProperty(ref _portToAnalyze, value);
        }

        public PortAnalysisResult PortAnalysisResult
        {
            get => _portAnalysisResult;
            set => SetProperty(ref _portAnalysisResult, value);
        }

        public ObservableCollection<int> RecentPorts
        {
            get => _recentPorts;
            set => SetProperty(ref _recentPorts, value);
        }

        #endregion

        #region Security Check Properties

        public SecurityCheckResult SecurityCheckResult
        {
            get => _securityCheckResult;
            set => SetProperty(ref _securityCheckResult, value);
        }

        public bool IsSecurityCheckRunning
        {
            get => _isSecurityCheckRunning;
            set => SetProperty(ref _isSecurityCheckRunning, value);
        }

        #endregion

        #endregion

        #region Commands

        public ICommand RefreshCommand { get; private set; }
        public ICommand ToggleRuleCommand { get; private set; }
        public ICommand DeleteRuleCommand { get; private set; }
        public ICommand CreateRuleCommand { get; private set; }
        public ICommand EditRuleCommand { get; private set; }
        public ICommand AnalyzePortCommand { get; private set; }
        public ICommand AnalyzeRecentPortCommand { get; private set; }
        public ICommand RunSecurityCheckCommand { get; private set; }
        public ICommand FixSecurityIssueCommand { get; private set; }
        public ICommand BackupRulesCommand { get; private set; }
        public ICommand RestoreRulesCommand { get; private set; }
        public ICommand SelectAllCommand { get; private set; }
        public ICommand DeselectAllCommand { get; private set; }
        public ICommand BulkToggleCommand { get; private set; }
        public ICommand BulkDeleteCommand { get; private set; }

        private void InitializeCommands()
        {
            RefreshCommand = new AsyncRelayCommand(async () => await LoadRulesAsync());
            ToggleRuleCommand = new AsyncRelayCommand(async o => await ToggleRuleAsync(o as FirewallRule ?? SelectedRule));
            DeleteRuleCommand = new AsyncRelayCommand(async o => await DeleteRuleAsync(o as FirewallRule ?? SelectedRule));
            CreateRuleCommand = new RelayCommand(o => ShowCreateRuleDialog());
            EditRuleCommand = new RelayCommand(o => ShowEditRuleDialog(o as FirewallRule ?? SelectedRule), o => (o as FirewallRule ?? SelectedRule) != null);
            AnalyzePortCommand = new AsyncRelayCommand(async () => await AnalyzePortAsync());
            AnalyzeRecentPortCommand = new AsyncRelayCommand(async o => await AnalyzePortAsync(Convert.ToInt32(o)));
            RunSecurityCheckCommand = new AsyncRelayCommand(async () => await RunSecurityCheckAsync());
            FixSecurityIssueCommand = new AsyncRelayCommand(async o => await FixSecurityIssueAsync(o as SecurityIssue));
            BackupRulesCommand = new AsyncRelayCommand(async () => await BackupRulesAsync());
            RestoreRulesCommand = new AsyncRelayCommand(async () => await RestoreRulesAsync());
            SelectAllCommand = new RelayCommand(o => SelectAll(true));
            DeselectAllCommand = new RelayCommand(o => SelectAll(false));
            BulkToggleCommand = new AsyncRelayCommand(async o => await BulkToggleAsync(Convert.ToBoolean(o)));
            BulkDeleteCommand = new AsyncRelayCommand(async () => await BulkDeleteAsync());
        }

        #endregion

        #region Methods

        private async Task LoadRulesAsync()
        {
            IsLoading = true;
            StatusMessage = "규칙 로딩 중...";

            try
            {
                var rules = await _firewallService.GetAllRulesAsync();
                Rules = new ObservableCollection<FirewallRule>(rules.OrderBy(r => r.Name));
                StatusMessage = $"✓ {rules.Count}개 규칙 로드됨";
            }
            catch (Exception ex)
            {
                StatusMessage = $"오류: {ex.Message}";
                MessageBox.Show($"규칙을 로드하는 중 오류가 발생했습니다.\n\n{ex.Message}",
                    "오류", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }

        private bool FilterRules(object item)
        {
            if (!(item is FirewallRule rule))
                return false;

            // 방향 필터
            if (!ShowInbound && rule.Direction == RuleDirection.Inbound)
                return false;
            if (!ShowOutbound && rule.Direction == RuleDirection.Outbound)
                return false;

            // 상태 필터
            if (!ShowEnabled && rule.Enabled)
                return false;
            if (!ShowDisabled && !rule.Enabled)
                return false;

            // 동작 필터
            if (!ShowAllow && rule.Action == RuleAction.Allow)
                return false;
            if (!ShowBlock && rule.Action == RuleAction.Block)
                return false;

            // 검색 필터
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                var searchLower = SearchText.ToLower();
                return rule.Name?.ToLower().Contains(searchLower) == true ||
                       rule.Description?.ToLower().Contains(searchLower) == true ||
                       rule.ApplicationName?.ToLower().Contains(searchLower) == true ||
                       rule.LocalPorts?.Contains(searchLower) == true;
            }

            return true;
        }

        private async Task ToggleRuleAsync(FirewallRule rule)
        {
            if (rule == null) return;

            if (!IsAdministrator)
            {
                MessageBox.Show("규칙을 수정하려면 관리자 권한이 필요합니다.",
                    "권한 필요", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var action = rule.Enabled ? "비활성화" : "활성화";
            var result = MessageBox.Show($"'{rule.Name}' 규칙을 {action}하시겠습니까?",
                "확인", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes) return;

            IsLoading = true;
            StatusMessage = $"규칙 {action} 중...";

            try
            {
                bool success = await _firewallService.SetRuleEnabledAsync(rule.Name, !rule.Enabled);
                if (success)
                {
                    rule.Enabled = !rule.Enabled;
                    StatusMessage = $"✓ 규칙이 {action}되었습니다";
                }
                else
                {
                    StatusMessage = $"규칙 {action} 실패";
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"오류: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task DeleteRuleAsync(FirewallRule rule)
        {
            if (rule == null) return;

            if (!IsAdministrator)
            {
                MessageBox.Show("규칙을 삭제하려면 관리자 권한이 필요합니다.",
                    "권한 필요", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"'{rule.Name}' 규칙을 삭제하시겠습니까?\n이 작업은 되돌릴 수 없습니다.",
                "삭제 확인", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes) return;

            IsLoading = true;
            StatusMessage = "규칙 삭제 중...";

            try
            {
                bool success = await _firewallService.DeleteRuleAsync(rule.Name);
                if (success)
                {
                    Rules.Remove(rule);
                    StatusMessage = "✓ 규칙이 삭제되었습니다";
                }
                else
                {
                    StatusMessage = "규칙 삭제 실패";
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"오류: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void ShowCreateRuleDialog()
        {
            var window = new Views.CreateRuleWindow();
            window.Owner = Application.Current.MainWindow;
            var result = window.ShowDialog();
            
            if (result == true)
            {
                _ = LoadRulesAsync();
            }
        }

        private void ShowEditRuleDialog(FirewallRule rule)
        {
            if (rule == null)
            {
                MessageBox.Show("수정할 규칙을 선택하세요.", "안내", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var window = new Views.CreateRuleWindow(rule);
            window.Owner = Application.Current.MainWindow;
            var result = window.ShowDialog();
            
            if (result == true)
            {
                _ = LoadRulesAsync();
            }
        }

        private async Task AnalyzePortAsync(int? port = null)
        {
            int targetPort;

            if (port.HasValue)
            {
                targetPort = port.Value;
            }
            else if (int.TryParse(PortToAnalyze, out int parsedPort))
            {
                targetPort = parsedPort;
            }
            else
            {
                MessageBox.Show("유효한 포트 번호를 입력하세요.", "입력 오류",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (targetPort < 1 || targetPort > 65535)
            {
                MessageBox.Show("포트 번호는 1-65535 사이여야 합니다.", "입력 오류",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            IsLoading = true;
            StatusMessage = $"포트 {targetPort} 분석 중...";

            try
            {
                var rules = await _firewallService.GetRulesByPortAsync(targetPort);

                var result = new PortAnalysisResult
                {
                    Port = targetPort,
                    RelatedRules = rules
                };

                // 포트 설명 추가
                result.PortDescription = result.GetCommonPortDescription();

                // 보안 분석
                bool hasAllowAll = rules.Any(r => r.Enabled && r.Action == RuleAction.Allow &&
                    r.Direction == RuleDirection.Inbound &&
                    (string.IsNullOrEmpty(r.RemoteAddresses) || r.RemoteAddresses == "*"));

                bool hasRestricted = rules.Any(r => r.Enabled && r.Action == RuleAction.Allow &&
                    r.Direction == RuleDirection.Inbound && r.IsRemoteRestricted);

                if (hasAllowAll && hasRestricted)
                {
                    result.HasConflict = true;
                    result.Warnings.Add("충돌 가능성: IP 제한 규칙과 전체 허용 규칙이 동시에 존재합니다.");
                }

                if (result.IsDangerousPort() && hasAllowAll)
                {
                    result.HasSecurityRisk = true;
                    result.Warnings.Add($"보안 위험: 위험 포트({targetPort})가 모든 IP에서 접근 가능합니다.");
                }

                if (!rules.Any(r => r.Enabled))
                {
                    result.OverallStatus = "차단됨";
                }
                else if (result.HasSecurityRisk)
                {
                    result.OverallStatus = "위험";
                }
                else if (result.HasConflict)
                {
                    result.OverallStatus = "주의";
                }
                else
                {
                    result.OverallStatus = "정상";
                }

                PortAnalysisResult = result;

                // 최근 포트 목록 업데이트
                if (!RecentPorts.Contains(targetPort))
                {
                    if (RecentPorts.Count >= 5)
                        RecentPorts.RemoveAt(RecentPorts.Count - 1);
                    RecentPorts.Insert(0, targetPort);
                }

                StatusMessage = $"✓ 포트 {targetPort}: {rules.Count}개 규칙 발견";
            }
            catch (Exception ex)
            {
                StatusMessage = $"오류: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task RunSecurityCheckAsync()
        {
            IsSecurityCheckRunning = true;
            StatusMessage = "보안 점검 실행 중...";

            try
            {
                SecurityCheckResult = await _securityCheckService.PerformSecurityCheckAsync(Rules.ToList());
                StatusMessage = $"✓ 보안 점검 완료 - 점수: {SecurityCheckResult.TotalScore}/100";
            }
            catch (Exception ex)
            {
                StatusMessage = $"오류: {ex.Message}";
                MessageBox.Show($"보안 점검 중 오류가 발생했습니다.\n\n{ex.Message}",
                    "오류", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsSecurityCheckRunning = false;
            }
        }

        private async Task FixSecurityIssueAsync(SecurityIssue issue)
        {
            if (issue?.RelatedRule == null) return;

            if (!IsAdministrator)
            {
                MessageBox.Show("규칙을 수정하려면 관리자 권한이 필요합니다.",
                    "권한 필요", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"'{issue.RelatedRule.Name}' 규칙을 비활성화하시겠습니까?",
                "조치 확인", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes) return;

            await ToggleRuleAsync(issue.RelatedRule);

            // 보안 점검 다시 실행
            await RunSecurityCheckAsync();
        }

        private async Task BackupRulesAsync()
        {
            var dialog = new SaveFileDialog
            {
                Title = "방화벽 규칙 백업",
                Filter = "FirewallEye 백업 (*.fwb)|*.fwb|JSON 파일 (*.json)|*.json",
                DefaultExt = ".fwb",
                FileName = $"방화벽백업_{DateTime.Now:yyyyMMdd_HHmmss}"
            };

            if (dialog.ShowDialog() != true) return;

            IsLoading = true;
            StatusMessage = "백업 생성 중...";

            try
            {
                var selectedRules = Rules.Where(r => r.IsSelected).ToList();
                var rulesToBackup = selectedRules.Count > 0 ? selectedRules : Rules.ToList();

                bool success = await _backupService.BackupRulesAsync(rulesToBackup, dialog.FileName);

                if (success)
                {
                    StatusMessage = $"✓ {rulesToBackup.Count}개 규칙이 백업되었습니다";
                    MessageBox.Show($"{rulesToBackup.Count}개 규칙이 백업되었습니다.\n\n파일: {dialog.FileName}",
                        "백업 완료", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    StatusMessage = "백업 실패";
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"오류: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task RestoreRulesAsync()
        {
            if (!IsAdministrator)
            {
                MessageBox.Show("규칙을 복원하려면 관리자 권한이 필요합니다.",
                    "권한 필요", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var dialog = new OpenFileDialog
            {
                Title = "방화벽 규칙 복원",
                Filter = "FirewallEye 백업 (*.fwb)|*.fwb|JSON 파일 (*.json)|*.json|모든 파일 (*.*)|*.*",
                DefaultExt = ".fwb"
            };

            if (dialog.ShowDialog() != true) return;

            IsLoading = true;
            StatusMessage = "백업 파일 로드 중...";

            try
            {
                var backupData = await _backupService.LoadBackupAsync(dialog.FileName);

                if (backupData == null)
                {
                    MessageBox.Show("유효하지 않은 백업 파일입니다.", "오류",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var result = MessageBox.Show(
                    $"백업 정보:\n" +
                    $"생성일: {backupData.CreatedAt}\n" +
                    $"PC명: {backupData.ComputerName}\n" +
                    $"규칙 수: {backupData.RuleCount}개\n\n" +
                    $"복원하시겠습니까?",
                    "복원 확인", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result != MessageBoxResult.Yes) return;

                StatusMessage = "규칙 복원 중...";
                int count = await _backupService.RestoreRulesAsync(backupData, _firewallService, true);

                StatusMessage = $"✓ {count}개 규칙이 복원되었습니다";
                MessageBox.Show($"{count}개 규칙이 복원되었습니다.", "복원 완료",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                // 규칙 목록 새로고침
                await LoadRulesAsync();
            }
            catch (Exception ex)
            {
                StatusMessage = $"오류: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void SelectAll(bool select)
        {
            foreach (var rule in Rules)
            {
                if (RulesView.Filter(rule))
                    rule.IsSelected = select;
            }
        }

        private async Task BulkToggleAsync(bool enable)
        {
            var selectedRules = Rules.Where(r => r.IsSelected).ToList();
            if (!selectedRules.Any())
            {
                MessageBox.Show("선택된 규칙이 없습니다.", "알림",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (!IsAdministrator)
            {
                MessageBox.Show("규칙을 수정하려면 관리자 권한이 필요합니다.",
                    "권한 필요", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var action = enable ? "활성화" : "비활성화";
            var result = MessageBox.Show($"{selectedRules.Count}개 규칙을 {action}하시겠습니까?",
                "일괄 수정", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes) return;

            IsLoading = true;
            int successCount = 0;

            foreach (var rule in selectedRules)
            {
                StatusMessage = $"규칙 {action} 중... ({successCount + 1}/{selectedRules.Count})";
                bool success = await _firewallService.SetRuleEnabledAsync(rule.Name, enable);
                if (success)
                {
                    rule.Enabled = enable;
                    successCount++;
                }
            }

            StatusMessage = $"✓ {successCount}개 규칙이 {action}되었습니다";
            IsLoading = false;
        }

        private async Task BulkDeleteAsync()
        {
            var selectedRules = Rules.Where(r => r.IsSelected).ToList();
            if (!selectedRules.Any())
            {
                MessageBox.Show("선택된 규칙이 없습니다.", "알림",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (!IsAdministrator)
            {
                MessageBox.Show("규칙을 삭제하려면 관리자 권한이 필요합니다.",
                    "권한 필요", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"{selectedRules.Count}개 규칙을 삭제하시겠습니까?\n이 작업은 되돌릴 수 없습니다.",
                "일괄 삭제", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes) return;

            IsLoading = true;
            int successCount = 0;

            foreach (var rule in selectedRules.ToList())
            {
                StatusMessage = $"규칙 삭제 중... ({successCount + 1}/{selectedRules.Count})";
                bool success = await _firewallService.DeleteRuleAsync(rule.Name);
                if (success)
                {
                    Rules.Remove(rule);
                    successCount++;
                }
            }

            StatusMessage = $"✓ {successCount}개 규칙이 삭제되었습니다";
            IsLoading = false;
        }

        #endregion
    }
}
