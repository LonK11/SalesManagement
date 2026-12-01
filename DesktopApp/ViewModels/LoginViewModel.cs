using DesktopApp.Commands;
using DesktopApp.Models;
using DesktopApp.Services;
using Shared.DTOs.Auth;
using System.ComponentModel;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Windows.Input;

namespace DesktopApp.ViewModels
{
    public class LoginViewModel : INotifyPropertyChanged
    {
        private readonly AuthApiService _authApiService;
        private readonly UserSession _userSession;
        public ICommand LoginCommand { get; }

        private string _login = string.Empty;
        private string _password = string.Empty;
        private string _errorMessage = string.Empty;
        private bool _isLoading;

        public string Login
        {
            get => _login;
            set
            {
                _login = value;
                OnPropertyChanged();
            }
        }

        public string Password
        {
            get => _password;
            set
            {
                _password = value;
                OnPropertyChanged();
            }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                _errorMessage = value;
                OnPropertyChanged();
            }
        }

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                OnPropertyChanged();
            }
        }

        public LoginViewModel(
            AuthApiService authApiService,
            UserSession userSession)
        {
            _authApiService = authApiService;
            _userSession = userSession;
            LoginCommand = new RelayCommand(
                async () => await LoginAsync()
                , () => !IsLoading);
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        public event Action? LoginSucceeded;

        protected void OnPropertyChanged(
            [CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
        private async Task LoginAsync()
        {
            ErrorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(Login) ||
                string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "Заполните логин и пароль.";
                return;
            }

            try
            {
                IsLoading = true;

                var dto = new LoginDto
                {
                    Login = Login,
                    Password = Password
                };

                var result = await _authApiService.LoginAsync(dto);

                if (result == null)
                {
                    ErrorMessage = "Неверный логин или пароль.";
                    return;

                }
                _userSession.SetUser(result);

                LoginSucceeded?.Invoke();
            }
            catch (HttpRequestException)
            {
                ErrorMessage = "Не удалось связаться с сервером.";
            }
            catch (Exception)
            {
                ErrorMessage = "Произошла непредвиденная ошибка.";
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}
