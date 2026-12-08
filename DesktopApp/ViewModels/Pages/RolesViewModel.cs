
using DesktopApp.Services;
using Shared.DTOs.Roles;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace DesktopApp.ViewModels.Pages
{
    public class RolesViewModel : INotifyPropertyChanged
    {
        private readonly RoleApiService _roleApiService;

        public ObservableCollection<RoleDto> Roles { get; set; } = new();

        private bool _isLoading;
        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                OnPropertyChanged();
            }
        }

        private string _errorMessage = string.Empty;
        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                _errorMessage = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(HasError));
            }
        }

        public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);

        public RolesViewModel(RoleApiService roleApiService)
        {
            _roleApiService = roleApiService;
        }

        public async Task LoadRolesAsync()
        {
            try
            {
                IsLoading = true;
                ErrorMessage = string.Empty;

                Roles.Clear();

                var roles = await _roleApiService.GetAllAsync();

                foreach (var role in roles)
                    Roles.Add(role);
            }
            catch
            {
                ErrorMessage = "Не удалось загрузить список ролей.";
            }
            finally
            {
                IsLoading = false;
            }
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
