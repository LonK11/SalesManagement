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
    public class OrdersController : ControllerBase
    {
        private readonly OrderService _orderService;

        public OrdersController(OrderService orderService)
        {
            _orderService = orderService;
        }

        /// <summary>
        /// Получает список всех заказов.
        /// </summary>
        [HttpGet]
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
        [HttpGet("{id}")]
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
        [HttpPost]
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
                    return StatusCode(500, "Не удалось обновить заказ.");
            }
        }
    }
}