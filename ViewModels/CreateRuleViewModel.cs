using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using FirewallEye.Helpers;
using FirewallEye.Models;
using FirewallEye.Services;

namespace FirewallEye.ViewModels
{
    /// <summary>
    /// 규칙 생성/수정 마법사 ViewModel
    /// </summary>
    public class CreateRuleViewModel : ViewModelBase
    {
        private readonly IFirewallService _firewallService;
        private FirewallRule _editingRule;
        private bool _isEditMode;

        private int _currentStep;
        private string _ruleName;
        private string _ruleDescription;
        private RuleDirection _direction;
        private RuleAction _action;
        private ProtocolType _protocol;
        private string _localPorts;
        private string _newIpAddress;
        private bool _profileDomain;
        private bool _profilePrivate;
        private bool _profilePublic;
        private RuleTemplate _selectedTemplate;
        private bool _useTemplate;
        private bool _isCreating;
        private string _errorMessage;
        private bool _allowAllIPs = true;

        public CreateRuleViewModel() : this(null)
        {
        }

        public CreateRuleViewModel(FirewallRule ruleToEdit)
        {
            _firewallService = new FirewallService();
            _editingRule = ruleToEdit;
            _isEditMode = ruleToEdit != null;

            // IP 주소 리스트 초기화
            RemoteAddressList = new ObservableCollection<string>();

            // 기본값 설정
            CurrentStep = _isEditMode ? 2 : 1; // 수정 모드면 2단계부터 시작
            Direction = RuleDirection.Inbound;
            Action = RuleAction.Allow;
            Protocol = ProtocolType.TCP;
            ProfileDomain = true;
            ProfilePrivate = true;
            ProfilePublic = false;
            AllowAllIPs = true;

            Templates = new ObservableCollection<RuleTemplate>(RuleTemplates.GetAllTemplates());

            // 수정 모드일 경우 기존 값 로드
            if (_isEditMode)
            {
                LoadExistingRule(ruleToEdit);
            }

            InitializeCommands();
        }

        private void LoadExistingRule(FirewallRule rule)
        {
            RuleName = rule.Name;
            RuleDescription = rule.Description;
            Direction = rule.Direction;
            Action = rule.Action;
            Protocol = rule.Protocol;
            LocalPorts = rule.LocalPorts;
            
            // IP 주소 파싱
            if (string.IsNullOrWhiteSpace(rule.RemoteAddresses) || rule.RemoteAddresses == "*")
            {
                AllowAllIPs = true;
            }
            else
            {
                // 먼저 IP 리스트를 채움
                RemoteAddressList.Clear();
                
                // 쉼표로만 구분 (IP/서브넷마스크 형식이므로 /는 구분자가 아님)
                var ips = rule.RemoteAddresses.Split(new[] { ',' }, System.StringSplitOptions.RemoveEmptyEntries);
                foreach (var ip in ips)
                {
                    var trimmed = ip.Trim();
                    // localsubnet, *, 빈값 제외하고 추가
                    if (!string.IsNullOrEmpty(trimmed) && trimmed != "*")
                    {
                        RemoteAddressList.Add(trimmed);
                    }
                }
                
                // IP 리스트를 채운 후에 AllowAllIPs를 false로 설정
                AllowAllIPs = false;
            }
            
            ProfileDomain = (rule.Profiles & NetworkProfile.Domain) != 0;
            ProfilePrivate = (rule.Profiles & NetworkProfile.Private) != 0;
            ProfilePublic = (rule.Profiles & NetworkProfile.Public) != 0;
        }

        #region Properties

        public bool IsEditMode => _isEditMode;
        public string WindowTitle => _isEditMode ? "방화벽 규칙 수정" : "새 방화벽 규칙 만들기";
        public string CreateButtonText => _isEditMode ? "규칙 수정" : "규칙 생성";

        public int CurrentStep
        {
            get => _currentStep;
            set
            {
                SetProperty(ref _currentStep, value);
                OnPropertyChanged(nameof(IsStep1));
                OnPropertyChanged(nameof(IsStep2));
                OnPropertyChanged(nameof(IsStep3));
                OnPropertyChanged(nameof(IsStep4));
                OnPropertyChanged(nameof(CanGoBack));
                OnPropertyChanged(nameof(CanGoNext));
            }
        }

        public bool IsStep1 => CurrentStep == 1;
        public bool IsStep2 => CurrentStep == 2;
        public bool IsStep3 => CurrentStep == 3;
        public bool IsStep4 => CurrentStep == 4;
        public bool CanGoBack => CurrentStep > 1;
        public bool CanGoNext => CurrentStep < 4 && ValidateCurrentStep();

        public string RuleName
        {
            get => _ruleName;
            set { SetProperty(ref _ruleName, value); OnPropertyChanged(nameof(CanGoNext)); }
        }

        public string RuleDescription
        {
            get => _ruleDescription;
            set => SetProperty(ref _ruleDescription, value);
        }

        public RuleDirection Direction
        {
            get => _direction;
            set => SetProperty(ref _direction, value);
        }

        public RuleAction Action
        {
            get => _action;
            set => SetProperty(ref _action, value);
        }

        public ProtocolType Protocol
        {
            get => _protocol;
            set => SetProperty(ref _protocol, value);
        }

        public string LocalPorts
        {
            get => _localPorts;
            set { SetProperty(ref _localPorts, value); OnPropertyChanged(nameof(CanGoNext)); }
        }

        // IP 주소 리스트
        public ObservableCollection<string> RemoteAddressList { get; }

        public bool HasNoIPs => RemoteAddressList.Count == 0;

        public string NewIpAddress
        {
            get => _newIpAddress;
            set => SetProperty(ref _newIpAddress, value);
        }

        public bool AllowAllIPs
        {
            get => _allowAllIPs;
            set 
            { 
                SetProperty(ref _allowAllIPs, value);
                OnPropertyChanged(nameof(ShowIpList));
            }
        }

        public bool ShowIpList => !AllowAllIPs;

        /// <summary>
        /// DataContext 설정 후 IP 리스트 UI 갱신을 위한 메서드
        /// </summary>
        public void RefreshIpListUI()
        {
            OnPropertyChanged(nameof(AllowAllIPs));
            OnPropertyChanged(nameof(ShowIpList));
            OnPropertyChanged(nameof(HasNoIPs));
            OnPropertyChanged(nameof(RemoteAddressList));
        }

        // RemoteAddresses는 최종 결과를 반환
        public string RemoteAddresses
        {
            get
            {
                if (AllowAllIPs || RemoteAddressList.Count == 0)
                    return "*";
                return string.Join(",", RemoteAddressList);
            }
        }

        public bool ProfileDomain
        {
            get => _profileDomain;
            set => SetProperty(ref _profileDomain, value);
        }

        public bool ProfilePrivate
        {
            get => _profilePrivate;
            set => SetProperty(ref _profilePrivate, value);
        }

        public bool ProfilePublic
        {
            get => _profilePublic;
            set => SetProperty(ref _profilePublic, value);
        }

        public ObservableCollection<RuleTemplate> Templates { get; }

        public RuleTemplate SelectedTemplate
        {
            get => _selectedTemplate;
            set
            {
                if (SetProperty(ref _selectedTemplate, value) && value != null)
                {
                    ApplyTemplate(value);
                }
            }
        }

        public bool UseTemplate
        {
            get => _useTemplate;
            set => SetProperty(ref _useTemplate, value);
        }

        public bool IsCreating
        {
            get => _isCreating;
            set => SetProperty(ref _isCreating, value);
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        public bool? DialogResult { get; private set; }

        #endregion

        #region Commands

        public ICommand NextCommand { get; private set; }
        public ICommand BackCommand { get; private set; }
        public ICommand CreateCommand { get; private set; }
        public ICommand CancelCommand { get; private set; }
        public ICommand SelectTemplateCommand { get; private set; }
        public ICommand AddIpCommand { get; private set; }
        public ICommand RemoveIpCommand { get; private set; }

        private void InitializeCommands()
        {
            NextCommand = new RelayCommand(o => GoNext(), o => CanGoNext);
            BackCommand = new RelayCommand(o => GoBack(), o => CanGoBack);
            CreateCommand = new AsyncRelayCommand(async () => await CreateRuleAsync());
            CancelCommand = new RelayCommand(o => Cancel());
            SelectTemplateCommand = new RelayCommand(o => SelectTemplate(o as RuleTemplate));
            AddIpCommand = new RelayCommand(o => AddIpAddress(), o => CanAddIp());
            RemoveIpCommand = new RelayCommand(o => RemoveIpAddress(o as string));
        }

        private bool CanAddIp()
        {
            return !string.IsNullOrWhiteSpace(NewIpAddress);
        }

        private void AddIpAddress()
        {
            if (string.IsNullOrWhiteSpace(NewIpAddress))
                return;

            var ip = NewIpAddress.Trim();
            
            // 중복 체크
            if (!RemoteAddressList.Contains(ip))
            {
                RemoteAddressList.Add(ip);
                OnPropertyChanged(nameof(RemoteAddresses));
                OnPropertyChanged(nameof(HasNoIPs));
            }
            
            NewIpAddress = string.Empty;
        }

        private void RemoveIpAddress(string ip)
        {
            if (ip != null && RemoteAddressList.Contains(ip))
            {
                RemoteAddressList.Remove(ip);
                OnPropertyChanged(nameof(RemoteAddresses));
                OnPropertyChanged(nameof(HasNoIPs));
            }
        }

        #endregion

        #region Methods

        private void GoNext()
        {
            if (CurrentStep < 4)
                CurrentStep++;
        }

        private void GoBack()
        {
            if (CurrentStep > 1)
                CurrentStep--;
        }

        private void Cancel()
        {
            DialogResult = false;
        }

        private void SelectTemplate(RuleTemplate template)
        {
            if (template != null)
            {
                SelectedTemplate = template;
                UseTemplate = true;
                CurrentStep = 2;
            }
        }

        private void ApplyTemplate(RuleTemplate template)
        {
            RuleName = template.Name;
            RuleDescription = template.Description;

            if (template.DefaultPorts.Any())
            {
                var firstPort = template.DefaultPorts.First();
                LocalPorts = firstPort.Port.ToString();
                Protocol = firstPort.Protocol;
            }

            ProfileDomain = (template.RecommendedProfiles & NetworkProfile.Domain) != 0;
            ProfilePrivate = (template.RecommendedProfiles & NetworkProfile.Private) != 0;
            ProfilePublic = (template.RecommendedProfiles & NetworkProfile.Public) != 0;

            if (template.RecommendIpRestriction)
            {
                AllowAllIPs = false;
            }
        }

        private bool ValidateCurrentStep()
        {
            switch (CurrentStep)
            {
                case 1:
                    return true; // 템플릿 선택은 선택사항
                case 2:
                    return !string.IsNullOrWhiteSpace(RuleName) && !string.IsNullOrWhiteSpace(LocalPorts);
                case 3:
                    return ProfileDomain || ProfilePrivate || ProfilePublic;
                default:
                    return true;
            }
        }

        private async System.Threading.Tasks.Task CreateRuleAsync()
        {
            if (!_firewallService.IsAdministrator())
            {
                ErrorMessage = "규칙을 수정하려면 관리자 권한이 필요합니다.";
                return;
            }

            IsCreating = true;
            ErrorMessage = null;

            try
            {
                var profiles = (NetworkProfile)0;
                if (ProfileDomain) profiles |= NetworkProfile.Domain;
                if (ProfilePrivate) profiles |= NetworkProfile.Private;
                if (ProfilePublic) profiles |= NetworkProfile.Public;

                var rule = new FirewallRule
                {
                    Name = RuleName,
                    Description = RuleDescription,
                    Enabled = _isEditMode ? _editingRule.Enabled : true,
                    Direction = Direction,
                    Action = Action,
                    Protocol = Protocol,
                    LocalPorts = LocalPorts,
                    RemoteAddresses = string.IsNullOrWhiteSpace(RemoteAddresses) ? "*" : RemoteAddresses,
                    Profiles = profiles
                };

                bool success;
                if (_isEditMode)
                {
                    // 기존 규칙 삭제 후 새로 생성 (Windows Firewall API는 직접 수정이 어려움)
                    await _firewallService.DeleteRuleAsync(_editingRule.Name);
                    success = await _firewallService.CreateRuleAsync(rule);
                }
                else
                {
                    success = await _firewallService.CreateRuleAsync(rule);
                }

                if (success)
                {
                    DialogResult = true;
                }
                else
                {
                    ErrorMessage = _isEditMode ? "규칙 수정에 실패했습니다." : "규칙 생성에 실패했습니다. 동일한 이름의 규칙이 있는지 확인하세요.";
                }
            }
            catch (System.Exception ex)
            {
                ErrorMessage = $"오류: {ex.Message}";
            }
            finally
            {
                IsCreating = false;
            }
        }

        #endregion
    }
}
