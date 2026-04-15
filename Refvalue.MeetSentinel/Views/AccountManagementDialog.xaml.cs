using Refvalue.MeetSentinel.Controls;
using Refvalue.MeetSentinel.ViewModels;

namespace Refvalue.MeetSentinel.Views
{
    /// <summary>
    /// AccountManagement.xaml 的交互逻辑
    /// </summary>
    public partial class AccountManagementDialog : MetroDialog
    {
        public AccountManagementDialogViewModel ViewModel { get; }

        public AccountManagementDialog(AccountManagementDialogViewModel viewModel)
        {
            InitializeComponent();
            ViewModel = viewModel;
            DataContext = ViewModel;
            Closing += (_, e) =>
            {
                Hide();
                e.Cancel = true;
            };
        }
    }
}
