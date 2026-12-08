
using DesktopApp.Services;
using Shared.DTOs.Cashiers;
using Shared.DTOs.Roles;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace DesktopApp.ViewModels.Windows
{
    public class EditCashierViewModel : INotifyPropertyChanged
    {
        private readonly RoleApiService _roleApiService;

        public ObservableCollection<RoleDto> Roles { get; } = new();

        public int Id { get; }

        private string _lastname = string.Empty;
        public string Lastname
        {
            get => _lastname;
            set { _lastname = value; OnPropertyChanged(); }
        }

        private string _firstname = string.Empty;
        public string Firstname
        {
            get => _firstname;
            set { _firstname = value; OnPropertyChanged(); }
        }

        private string _surname = string.Empty;
        public string Surname
        {
            get => _surname;
            set { _surname = value; OnPropertyChanged(); }
        }

        private string _login = string.Empty;
        public string Login
        {
            get => _login;
            set { _login = value; OnPropertyChanged(); }
        }

        private string _password = string.Empty;
        public string Password
        {
            get => _password;
            set { _password = value; OnPropertyChanged(); }
        }

        private int _idRole;
        public int IdRole
        {
            get => _idRole;
            set { _idRole = value; OnPropertyChanged(); }
        }

        public EditCashierViewModel(
            CashierDto cashier,
            RoleApiService roleApiService)
        {
            _roleApiService = roleApiService;

            Id = cashier.Id;
            Lastname = cashier.Lastname;
            Firstname = cashier.Firstname;
            Surname = cashier.Surname ?? string.Empty;
            Login = cashier.Login;
            IdRole = cashier.IdRole;
        }

        public async Task LoadRolesAsync()
        {
            var roles = await _roleApiService.GetAllAsync();

            Roles.Clear();

            foreach (var role in roles)
                Roles.Add(role);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(
            [CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
    }
}
