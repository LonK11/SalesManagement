
using DesktopApp.Services;
using DesktopApp.ViewModels.Pages;
using System.Windows.Controls;

namespace DesktopApp.Views
{
    public partial class RolesPage : Page
    {
        private readonly RolesViewModel _viewModel;

        public RolesPage(RoleApiService roleApiService)
        {
            InitializeComponent();

            _viewModel = new RolesViewModel(roleApiService);
            DataContext = _viewModel;

            Loaded += RolesPage_Loaded;
        }

        private async void RolesPage_Loaded(
            object sender, System.Windows.RoutedEventArgs e)
        {
            await _viewModel.LoadRolesAsync();
        }
    }
}
