using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.DTOs.Orders;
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
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] CreateOrderDto dto)
        {
            var result = await _orderService.CreateAsync(dto);

            return result.Status switch
            {
                OrderCreateStatus.Created => CreatedAtAction(
                    nameof(GetById),
                    new { id = result.Order!.Id },
                    result.Order),

                OrderCreateStatus.ClientNotFound => NotFound(new
                {
                    message = "Указанный клиент не найден."
                }),

                OrderCreateStatus.CashierNotFound => NotFound(new
                {
                    message = "Указанный кассир не найден."
                }),

                OrderCreateStatus.ProductNotFound => NotFound(new
                {
                    message = "Указанный товар не найден."
                }),

                OrderCreateStatus.InsufficientStock => Conflict(new
                {
                    message = "Недостаточно товара на складе."
                }),

                _ => StatusCode(StatusCodes.Status500InternalServerError)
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
        public async Task<IActionResult> Update(int id, UpdateOrderDto dto)
        {
            var result = await _orderService.UpdateAsync(id, dto);

            switch (result.Status)
            {
                case OrderUpdateStatus.Updated:
                    return Ok(result.Order);

                case OrderUpdateStatus.NotFound:
                    return NotFound("Заказ не найден.");

                case OrderUpdateStatus.ClientNotFound:
                    return NotFound("Указанный клиент не найден.");

                case OrderUpdateStatus.CashierNotFound:
                    return NotFound("Указанный кассир не найден.");

                case OrderUpdateStatus.ProductNotFound:
                    return NotFound("Указанный товар не найден.");

                case OrderUpdateStatus.InsufficientStock:
                    return Conflict("Недостаточно товара на складе.");

                default:
                    return StatusCode(StatusCodes.Status500InternalServerError,
                        "Не удалось обновить заказ.");
            }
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

            switch (result.Status)
            {
                case OrderDeleteStatus.Deleted:
                    return NoContent();

                case OrderDeleteStatus.NotFound:
                    return NotFound("Заказ не найден.");

                default:
                    return StatusCode(500, "Не удалось удалить заказ.");
            }
        }
    }
}