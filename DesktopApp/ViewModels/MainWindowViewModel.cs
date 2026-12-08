using DesktopApp.Models;
using DesktopApp.Services;

namespace DesktopApp.ViewModels
{
    public class MainWindowViewModel
    {
        private readonly UserSession _userSession;
        private readonly ProductApiService _productApiService;

        public MainWindowViewModel(
            UserSession userSession,
            ProductApiService productApiService)
        {
            _userSession = userSession;
            _productApiService = productApiService;
        }
    }
}
