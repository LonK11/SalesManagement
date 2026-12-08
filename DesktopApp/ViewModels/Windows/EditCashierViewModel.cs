
using DesktopApp.Services;
using Shared.DTOs.Cashiers;
using Shared.DTOs.Roles;
using System.Collections;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace DesktopApp.ViewModels.Windows
{
    public class EditCashierViewModel : INotifyPropertyChanged, INotifyDataErrorInfo
    {
        private readonly RoleApiService _roleApiService;
        private readonly Dictionary<string, List<string>> _errors = new();

        public ObservableCollection<RoleDto> Roles { get; } = new();

        public int Id { get; }

        private string _lastname = string.Empty;
        public string Lastname
        {
            get => _lastname;
            set
            {
                _lastname = value;
                OnPropertyChanged();
                ValidateProperty(nameof(Lastname));
            }
        }

        private string _firstname = string.Empty;
        public string Firstname
        {
            get => _firstname;
            set
            {
                _firstname = value;
                OnPropertyChanged();
                ValidateProperty(nameof(Firstname));
            }
        }

        private string _surname = string.Empty;
        public string Surname
        {
            get => _surname;
            set
            {
                _surname = value;
                OnPropertyChanged();
                ValidateProperty(nameof(Surname));
            }
        }

        private string _login = string.Empty;
        public string Login
        {
            get => _login;
            set
            {
                _login = value;
                OnPropertyChanged();
                ValidateProperty(nameof(Login));
            }
        }

        private string _password = string.Empty;
        public string Password
        {
            get => _password;
            set
            {
                _password = value;
                OnPropertyChanged();
                ValidateProperty(nameof(Password));
            }
        }

        private int _idRole;
        public int IdRole
        {
            get => _idRole;
            set
            {
                _idRole = value;
                OnPropertyChanged();
                ValidateProperty(nameof(IdRole));
            }
        }

        public string PasswordError =>
            _errors.TryGetValue(nameof(Password), out var errors)
                ? errors.FirstOrDefault() ?? string.Empty
                : string.Empty;

        public bool HasErrors => _errors.Count > 0;

        public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;

        public EditCashierViewModel(
            CashierDto cashier,
            RoleApiService roleApiService)
        {
            _roleApiService = roleApiService;

            Id = cashier.Id;

            // Заполняем исходные данные без запуска валидации
            _lastname = cashier.Lastname;
            _firstname = cashier.Firstname;
            _surname = cashier.Surname ?? string.Empty;
            _login = cashier.Login;
            _idRole = cashier.IdRole;
        }

        public async Task LoadRolesAsync()
        {
            var roles = await _roleApiService.GetAllAsync();

            Roles.Clear();

            foreach (var role in roles)
                Roles.Add(role);
        }

        public IEnumerable GetErrors(string? propertyName)
        {
            if (string.IsNullOrEmpty(propertyName))
                return Enumerable.Empty<string>();

            return _errors.TryGetValue(propertyName, out var errors)
                ? errors
                : Enumerable.Empty<string>();
        }

        private void ValidateProperty(string propertyName)
        {
            var errors = new List<string>();

            switch (propertyName)
            {
                case nameof(Lastname):
                    if (string.IsNullOrWhiteSpace(Lastname))
                        errors.Add("Введите фамилию.");
                    else if (Lastname.Length > 50)
                        errors.Add("Фамилия не должна превышать 50 символов.");
                    break;

                case nameof(Firstname):
                    if (string.IsNullOrWhiteSpace(Firstname))
                        errors.Add("Введите имя.");
                    else if (Firstname.Length > 50)
                        errors.Add("Имя не должно превышать 50 символов.");
                    break;

                case nameof(Surname):
                    if (Surname.Length > 50)
                        errors.Add("Отчество не должно превышать 50 символов.");
                    break;

                case nameof(Login):
                    if (string.IsNullOrWhiteSpace(Login))
                        errors.Add("Введите логин.");
                    else if (Login.Length > 50)
                        errors.Add("Логин не должен превышать 50 символов.");
                    break;

                case nameof(Password):
                    if (!string.IsNullOrEmpty(Password) &&
                        Password.Length < 8)
                    {
                        errors.Add("Новый пароль должен содержать не менее 8 символов.");
                    }
                    break;

                case nameof(IdRole):
                    if (IdRole <= 0)
                        errors.Add("Выберите роль.");
                    break;
            }

            if (errors.Count > 0)
                _errors[propertyName] = errors;
            else
                _errors.Remove(propertyName);

            ErrorsChanged?.Invoke(
                this,
                new DataErrorsChangedEventArgs(propertyName));

            OnPropertyChanged(nameof(HasErrors));

            if (propertyName == nameof(Password))
                OnPropertyChanged(nameof(PasswordError));
        }

        public void ValidateAll()
        {
            ValidateProperty(nameof(Lastname));
            ValidateProperty(nameof(Firstname));
            ValidateProperty(nameof(Surname));
            ValidateProperty(nameof(Login));
            ValidateProperty(nameof(Password));
            ValidateProperty(nameof(IdRole));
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
