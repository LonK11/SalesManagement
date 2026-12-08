using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.DTOs.Orders;
using System.Security.Claims;
using WebAPI.Services;

namespace WebAPI.Controllers
{
    /// <summary>
    /// Обработка сущности Order.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly OrderService _orderService;

        /// <summary>
        /// Инициализирует контроллер заказов.
        /// </summary>
        /// <param name="orderService">Сервис для работы с заказами.</param>
        public OrdersController(OrderService orderService)
        {
            _orderService = orderService;
        }

        /// <summary>
        /// Получает список всех заказов.
        /// </summary>
        /// <returns>Список заказов.</returns>
        [HttpGet]
        [Authorize(Roles = "Admin,Cashier")]
        [ProducesResponseType(typeof(List<OrderDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAll()
        {
            var orders = await _orderService.GetAllAsync();

            return Ok(orders);
        }

        /// <summary>
        /// Получает заказ по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор заказа.</param>
        /// <returns>Найденный заказ.</returns>
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Cashier")]
        [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById(int id)
        {
            var order = await _orderService.GetByIdAsync(id);

            if (order == null)
                return NotFound();

            return Ok(order);
        }

        /// <summary>
        /// Создаёт новый заказ.
        /// </summary>
        /// <param name="dto">Данные для создания заказа.</param>
        /// <returns>Созданный заказ.</returns>
        [HttpPost]
        [Authorize(Roles = "Admin,Cashier")]
        [ProducesResponseType(typeof(OrderDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] CreateOrderDto dto)
        {
            int cashierId;

            if (User.IsInRole("Cashier"))
            {
                var cashierIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (!int.TryParse(cashierIdClaim, out cashierId))
                    return Unauthorized();
            }
            else
            {
                cashierId = dto.Id_Cashier;
            }

            var result = await _orderService.CreateAsync(dto, cashierId);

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
        /// Обновляет существующий заказ.
        /// </summary>
        /// <param name="id">Идентификатор заказа.</param>
        /// <param name="dto">Новые данные заказа.</param>
        /// <returns>Обновлённый заказ.</returns>
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateOrderDto dto)
        {
            var result = await _orderService.UpdateAsync(id, dto);

            return result.Status switch
            {
                ServiceStatus.Success => Ok(result.Data),

                ServiceStatus.NotFound => NotFound(new { message = result.Error }),

                ServiceStatus.Conflict => Conflict(new { message = result.Error }),

                _ => BadRequest(new { message = result.Error })
            };
        }

        /// <summary>
        /// Удаляет заказ и возвращает товар на склад.
        /// </summary>
        /// <param name="id">Идентификатор заказа.</param>
        /// <returns>Результат удаления.</returns>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _orderService.DeleteAsync(id);

            return result.Status switch
            {
                ServiceStatus.Success => NoContent(),

                ServiceStatus.NotFound => NotFound(new { message = result.Error }),

                _ => BadRequest(new { message = result.Error })
            };
        }
    }
}