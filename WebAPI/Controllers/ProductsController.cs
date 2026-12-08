using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.DTOs.Products;
using WebAPI.Services;

namespace WebAPI.Controllers
{
    /// <summary>
    /// Обработка сущности Product
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly ProductService _productService;

        public ProductsController(ProductService productService)
        {
            _productService = productService;
        }

        /// <summary>
        /// Получает список всех товаров.
        /// </summary>
        /// <returns>
        /// Список товаров и HTTP-статус 200 OK.
        /// </returns>
        [HttpGet]
        [ProducesResponseType(typeof(List<ProductDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAll()
        {
            var products = await _productService.GetAllAsync();

            return Ok(products);
        }

        /// <summary>
        /// Получает товар по его идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор товара.</param>
        /// <returns>Товар или статус 404, если он не найден.</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _productService.GetByIdAsync(id);

            if (product == null)
                return NotFound();

            return Ok(product);
        }

        /// <summary>
        /// Создаёт новый товар.
        /// </summary>
        /// <param name="dto">Данные нового товара.</param>
        /// <returns>Созданный товар.</returns>
        [HttpPost]
        [Authorize(Roles = "Admin,Cashier")]
        [ProducesResponseType(typeof(ProductDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
        {
            var result = await _productService.CreateAsync(dto);

            return result.Status switch
            {
                ServiceStatus.Success => CreatedAtAction(
                    nameof(GetById),
                    new { id = result.Data!.Id },
                    result.Data),

                ServiceStatus.Conflict => Conflict(new { message = result.Error }),

                _ => BadRequest(new { message = result.Error })
            };
        }

        /// <summary>
        /// Обновляет существующий товар.
        /// </summary>
        /// <param name="id">Идентификатор товара.</param>
        /// <param name="dto">Новые данные товара.</param>
        /// <returns>Обновлённый товар.</returns>
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Cashier")]
        [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateProductDto dto)
        {
            var result = await _productService.UpdateAsync(id, dto);

            return result.Status switch
            {
                ServiceStatus.Success => Ok(result.Data),

                ServiceStatus.NotFound => NotFound(new { message = result.Error }),

                ServiceStatus.Conflict => Conflict(new { message = result.Error }),

                _ => BadRequest(new { message = result.Error })
            };
        }

        /// <summary>
        /// Удаляет товар по его идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор товара.</param>
        /// <returns>Результат удаления товара.</returns>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Cashier")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _productService.DeleteAsync(id);

            return result.Status switch
            {
                ServiceStatus.Success => NoContent(),

                ServiceStatus.NotFound => NotFound(new { message = result.Error }),

                ServiceStatus.Conflict => Conflict(new { message = result.Error }),

                _ => BadRequest(new { message = result.Error })
            };
        }
    }
}