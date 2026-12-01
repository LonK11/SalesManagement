using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.DTOs.Cashiers;
using WebAPI.Services;

namespace WebAPI.Controllers
{
    /// <summary>
    /// Обработка сущности Cashier.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class CashiersController : ControllerBase
    {
        private readonly CashierService _cashierService;

        public CashiersController(CashierService cashierService)
        {
            _cashierService = cashierService;
        }
        /// <summary>
        /// Получает список всех кассиров.
        /// </summary>
        /// <returns>
        /// Список кассиров.
        /// </returns>
        [HttpGet]
        [ProducesResponseType(typeof(List<CashierDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAll()
        {
            var cashiers = await _cashierService.GetAllAsync();

            return Ok(cashiers);
        }

        /// <summary>
        /// Получает кассира по его идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор кассира.</param>
        /// <returns>
        /// Кассир или статус 404, если он не найден.
        /// </returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(CashierDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById(int id)
        {
            var cashier = await _cashierService.GetByIdAsync(id);
            if (cashier == null)
                return NotFound();

            return Ok(cashier); 
        }
        /// <summary>
        /// Создаёт нового кассира.
        /// </summary>
        /// <param name="dto">Данные нового кассира.</param>
        /// <returns>Результат создания кассира.</returns>
        [HttpPost]
        [ProducesResponseType(typeof(CashierDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] CreateCashierDto dto)
        {
            var result = await _cashierService.CreateAsync(dto);

            return result.Status switch
            {
                CashierCreateStatus.Created => CreatedAtAction(
                    nameof(GetById),
                    new { id = result.Cashier!.Id },
                    result.Cashier),

                CashierCreateStatus.LoginExists => Conflict(new
                {
                    message = "Кассир с таким логином уже существует."
                }),

                CashierCreateStatus.RoleNotFound => BadRequest(new
                {
                    message = "Указанная роль не существует."
                }),

                _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }
        /// <summary>
        /// Обновляет данные существующего кассира.
        /// </summary>
        /// <param name="id">Идентификатор кассира.</param>
        /// <param name="dto">Новые данные кассира.</param>
        /// <returns>Результат обновления кассира.</returns>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(CashierDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateCashierDto dto)
        {
            var result = await _cashierService.UpdateAsync(id, dto);

            return result.Status switch
            {
                CashierUpdateStatus.Updated => Ok(result.Cashier),

                CashierUpdateStatus.NotFound => NotFound(new
                {
                    message = "Кассир не найден."
                }),

                CashierUpdateStatus.LoginExists => Conflict(new
                {
                    message = "Кассир с таким логином уже существует."
                }),

                CashierUpdateStatus.RoleNotFound => BadRequest(new
                {
                    message = "Указанная роль не существует."
                }),

                _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }
        /// <summary>
        /// Удаляет кассира по его идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор кассира.</param>
        /// <returns>Результат удаления кассира.</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _cashierService.DeleteAsync(id);

            return result switch
            {
                CashierDeleteResult.Deleted => NoContent(),

                CashierDeleteResult.NotFound => NotFound(),

                CashierDeleteResult.HasOrders => Conflict(new
                {
                    message = "Нельзя удалить кассира, у которого есть заказы."
                }),

                _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }
    }
}
