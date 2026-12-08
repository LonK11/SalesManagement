
using DesktopApp.Handlers;
using DesktopApp.Models;
using DesktopApp.Services;
using DesktopApp.Views;
using System.Net.Http;
using System.Windows;

namespace DesktopApp
{
    public partial class App : Application
    {
        private HttpClient _httpClient = null!;
        private UserSession _userSession = null!;

        public AuthApiService AuthApiService { get; private set; } = null!;

        public ProductApiService ProductApiService { get; private set; } = null!;
        public ClientApiService ClientApiService { get; private set; } = null!;
        public CashierApiService CashierApiService { get; private set; } = null!;
        public RoleApiService RoleApiService { get; private set; } = null!;
        public OrderApiService OrderApiService { get; private set; } = null!;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            ShutdownMode = ShutdownMode.OnLastWindowClose;

            _userSession = new UserSession();

            var authTokenHandler = new AuthTokenHandler(_userSession)
            {
                InnerHandler = new HttpClientHandler()
            };

            _httpClient = new HttpClient(authTokenHandler)
            {
                BaseAddress = new Uri("https://localhost:7279/")
            };

            AuthApiService = new AuthApiService(_httpClient);

            ProductApiService = new ProductApiService(_httpClient);
            ClientApiService = new ClientApiService(_httpClient);
            CashierApiService = new CashierApiService(_httpClient);
            RoleApiService = new RoleApiService(_httpClient);
            OrderApiService = new OrderApiService(_httpClient);

            var loginWindow = new LoginWindow(AuthApiService, _userSession);
            loginWindow.Show();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _httpClient.Dispose();
            base.OnExit(e);
        }
    }
}
