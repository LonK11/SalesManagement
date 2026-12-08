
using DesktopApp.Services;
using Shared.DTOs.Orders;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace DesktopApp.ViewModels.Pages
{
    public class OrdersViewModel : INotifyPropertyChanged
    {
        private readonly OrderApiService _orderApiService;

        public ObservableCollection<OrderDto> Orders { get; set; } = new();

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

        public OrdersViewModel(OrderApiService orderApiService)
        {
            _orderApiService = orderApiService;
        }

        public async Task LoadOrdersAsync()
        {
            try
            {
                IsLoading = true;
                ErrorMessage = string.Empty;

                var orders = await _orderApiService.GetAllAsync();

                Orders.Clear();

                foreach (var order in orders)
                    Orders.Add(order);
            }
            catch
            {
                ErrorMessage = "Не удалось загрузить список заказов. Проверьте подключение к серверу.";
            }
            finally
            {
                IsLoading = false;
            }
        }

        public async Task<bool> CreateOrderAsync(CreateOrderDto dto)
        {
            try
            {
                IsLoading = true;
                ErrorMessage = string.Empty;

                var order = await _orderApiService.CreateAsync(dto);

                if (order == null)
                {
                    ErrorMessage = "Сервер не вернул созданный заказ.";
                    return false;
                }

                Orders.Add(order);
                return true;
            }
            catch
            {
                ErrorMessage = "Не удалось создать заказ. Проверьте введённые данные и наличие товара на складе.";
                return false;
            }
            finally
            {
                IsLoading = false;
            }
        }

        public async Task<bool> UpdateOrderAsync(int id, UpdateOrderDto dto)
        {
            try
            {
                IsLoading = true;
                ErrorMessage = string.Empty;

                var updatedOrder = await _orderApiService.UpdateAsync(id, dto);

                if (updatedOrder == null)
                {
                    ErrorMessage = "Сервер не вернул обновлённый заказ.";
                    return false;
                }

                var oldOrder = Orders.FirstOrDefault(o => o.Id == id);

                if (oldOrder != null)
                    Orders[Orders.IndexOf(oldOrder)] = updatedOrder;

                return true;
            }
            catch
            {
                ErrorMessage = "Не удалось обновить заказ. Проверьте данные и остаток товара.";
                return false;
            }
            finally
            {
                IsLoading = false;
            }
        }

        public async Task<bool> DeleteOrderAsync(int id)
        {
            try
            {
                IsLoading = true;
                ErrorMessage = string.Empty;

                await _orderApiService.DeleteAsync(id);

                var order = Orders.FirstOrDefault(o => o.Id == id);

                if (order != null)
                    Orders.Remove(order);

                return true;
            }
            catch
            {
                ErrorMessage = "Не удалось удалить заказ.";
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
                this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
