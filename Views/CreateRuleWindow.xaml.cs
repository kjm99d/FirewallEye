using System.Windows;
using FirewallEye.Models;
using FirewallEye.ViewModels;

namespace FirewallEye.Views
{
    /// <summary>
    /// CreateRuleWindow.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class CreateRuleWindow : Window
    {
        private CreateRuleViewModel _viewModel;

        public CreateRuleWindow() : this(null)
        {
        }

        public CreateRuleWindow(FirewallRule ruleToEdit)
        {
            InitializeComponent();
            
            _viewModel = new CreateRuleViewModel(ruleToEdit);
            DataContext = _viewModel;
            
            // DataContext 설정 후 UI 갱신을 위해 명시적으로 알림
            if (ruleToEdit != null)
            {
                _viewModel.RefreshIpListUI();
            }
            
            // 타이틀 설정
            Title = _viewModel.WindowTitle;
            
            // ViewModel의 DialogResult 변경 감지
            _viewModel.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(CreateRuleViewModel.DialogResult))
                {
                    if (_viewModel.DialogResult.HasValue)
                    {
                        DialogResult = _viewModel.DialogResult;
                        Close();
                    }
                }
            };
        }

        private void SpecificIpRadio_Checked(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.AllowAllIPs = false;
            }
        }
    }
}
