
using DesktopApp.Services;
using Shared.DTOs.Cashiers;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace DesktopApp.ViewModels.Pages
{
    public class CashiersViewModel : INotifyPropertyChanged
    {
        private readonly CashierApiService _cashierApiService;

        public ObservableCollection<CashierDto> Cashiers { get; set; } = new();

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

        public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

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

        public CashiersViewModel(CashierApiService cashierApiService)
        {
            _cashierApiService = cashierApiService;
        }

        public async Task LoadCashiersAsync()
        {
            try
            {
                IsLoading = true;
                ErrorMessage = string.Empty;

                var cashiers = await _cashierApiService.GetAllAsync();

                Cashiers.Clear();

                foreach (var cashier in cashiers)
                    Cashiers.Add(cashier);
            }
            catch
            {
                ErrorMessage = "Не удалось загрузить список кассиров.";
            }
            finally
            {
                IsLoading = false;
            }
        }

        public async Task<bool> CreateCashierAsync(CreateCashierDto dto)
        {
            try
            {
                IsLoading = true;
                ErrorMessage = string.Empty;

                var cashier = await _cashierApiService.CreateAsync(dto);

                if (cashier == null)
                {
                    ErrorMessage = "Сервер не вернул созданного кассира.";
                    return false;
                }

                Cashiers.Add(cashier);
                return true;
            }
            catch
            {
                ErrorMessage = "Не удалось создать кассира. Проверьте логин и выбранную роль.";
                return false;
            }
            finally
            {
                IsLoading = false;
            }
        }

        public async Task<bool> UpdateCashierAsync(int id, UpdateCashierDto dto)
        {
            try
            {
                IsLoading = true;
                ErrorMessage = string.Empty;

                var updatedCashier = await _cashierApiService.UpdateAsync(id, dto);

                if (updatedCashier == null)
                {
                    ErrorMessage = "Сервер не вернул обновлённого кассира.";
                    return false;
                }

                var oldCashier = Cashiers.FirstOrDefault(c => c.Id == id);

                if (oldCashier != null)
                    Cashiers[Cashiers.IndexOf(oldCashier)] = updatedCashier;

                return true;
            }
            catch
            {
                ErrorMessage = "Не удалось обновить данные кассира.";
                return false;
            }
            finally
            {
                IsLoading = false;
            }
        }

        public async Task<bool> DeleteCashierAsync(int id)
        {
            try
            {
                IsLoading = true;
                ErrorMessage = string.Empty;

                await _cashierApiService.DeleteAsync(id);

                var cashier = Cashiers.FirstOrDefault(c => c.Id == id);

                if (cashier != null)
                    Cashiers.Remove(cashier);

                return true;
            }
            catch
            {
                ErrorMessage = "Не удалось удалить кассира. Возможно, у него есть связанные заказы.";
                return false;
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
