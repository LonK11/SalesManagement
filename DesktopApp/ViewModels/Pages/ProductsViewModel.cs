using DesktopApp.Services;
using Shared.DTOs.Products;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net.Http;
using System.Runtime.CompilerServices;

namespace DesktopApp.ViewModels.Pages
{
    public class ProductsViewModel : INotifyPropertyChanged
    {
        private readonly ProductApiService _productApiService;
        public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

        public ObservableCollection<ProductDto> Products { get; set; }
            = new ObservableCollection<ProductDto>();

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

        public ProductsViewModel(ProductApiService productApiService)
        {
            _productApiService = productApiService;
        }

        public async Task LoadProductsAsync()
        {
            try
            {
                IsLoading = true;
                ErrorMessage = string.Empty;

                var products = await _productApiService.GetAllAsync();

                Products.Clear();

                foreach (var product in products)
                {
                    Products.Add(product);
                }
            }
            catch (HttpRequestException)
            {
                ErrorMessage = "Не удалось связаться с сервером.";
            }
            catch (Exception)
            {
                ErrorMessage = "Произошла ошибка при загрузке товаров.";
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
        public async Task<bool> CreateProductAsync(CreateProductDto dto)
        {
            try
            {
                ErrorMessage = string.Empty;
                IsLoading = true;

                var createdProduct = await _productApiService.CreateAsync(dto);

                if (createdProduct == null)
                {
                    ErrorMessage = "Сервер не вернул созданный товар.";
                    return false;
                }

                Products.Add(createdProduct);
                return true;
            }

            catch (HttpRequestException ex) when (
                ex.StatusCode == System.Net.HttpStatusCode.Forbidden)
            {
                ErrorMessage = "У вас нет прав для добавления товаров.";
                return false;
            }
            catch (HttpRequestException ex) when (
                ex.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                ErrorMessage = "Необходимо авторизоваться заново.";
                return false;
            }
            catch (HttpRequestException)
            {
                ErrorMessage = "Не удалось связаться с сервером. Проверьте подключение.";
                return false;
            }
            catch (Exception)
            {
                ErrorMessage = "Не удалось создать товар.";
                return false;
            }

            finally
            {
                IsLoading = false;
            }
        }
        public async Task<bool> UpdateProductAsync(int id, UpdateProductDto dto)
        {
            try
            {
                ErrorMessage = string.Empty;
                IsLoading = true;

                var updatedProduct = await _productApiService.UpdateAsync(id, dto);

                if (updatedProduct == null)
                {
                    ErrorMessage = "Сервер не вернул обновлённый товар.";
                    return false;
                }

                var existingProduct = Products.FirstOrDefault(p => p.Id == id);

                if (existingProduct != null)
                {
                    int index = Products.IndexOf(existingProduct);
                    Products[index] = updatedProduct;
                }

                return true;
            }
            catch (HttpRequestException)
            {
                ErrorMessage = "Не удалось связаться с сервером.";
                return false;
            }
            catch (Exception)
            {
                ErrorMessage = "Не удалось обновить товар.";
                return false;
            }
            finally
            {
                IsLoading = false;
            }
        }
        public async Task<bool> DeleteProductAsync(int id)
        {
            try
            {
                ErrorMessage = string.Empty;
                IsLoading = true;

                await _productApiService.DeleteAsync(id);

                var product = Products.FirstOrDefault(p => p.Id == id);

                if (product != null)
                {
                    Products.Remove(product);
                }

                return true;
            }
            catch (HttpRequestException ex)
            {
                ErrorMessage = ex.Message.Contains("409")
                    ? "Нельзя удалить товар, который используется в заказах."
                    : "Не удалось удалить товар. Проверьте подключение к серверу.";

                return false;
            }
            catch (Exception)
            {
                ErrorMessage = "Произошла ошибка при удалении товара.";
                return false;
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}