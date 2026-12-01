using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.DTOs;
using WebAPI.Services;

namespace WebAPI.Controllers
{
    /// <summary>
    /// Обработка сущности Client
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class ClientsController : ControllerBase
    {
        private readonly ClientService _clientService;

        public ClientsController(ClientService clientService)
        {
            _clientService = clientService;
        }
        /// <summary>
        /// Получает список всех клиентов.
        /// </summary>
        /// <returns>
        /// Список клиентов и HTTP-статус 200 OK.
        /// </returns>
        [HttpGet]
        [ProducesResponseType(typeof(List<ClientDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAll()
        {
            var client = await _clientService.GetAllAsync();

            return Ok(client);
        }

        /// <summary>
        /// Получает клиента по его идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор клиента.</param>
        /// <returns>Клиента или статус 404, если он не найден.</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ClientDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById(int id)
        {
            var client = await _clientService.GetByIdAsync(id);

            if (client == null)
                return NotFound();

            return Ok(client);
        }
        /// <summary>
        /// Создаёт нового клиента.
        /// </summary>
        /// <param name="dto">Данные нового клиента.</param>
        /// <returns>Созданный клиент.</returns>>
        [HttpPost]
        [ProducesResponseType(typeof(ClientDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] CreateClientDto dto)
        {
            var client = await _clientService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById), 
                new { id = client.Id },
                client);
        }
        /// <summary>
        /// Обновляет существующего клиента.
        /// </summary>
        /// <param name="id">Идентификатор клиента.</param>
        /// <param name="dto">Данные для обновления клиента.</param>
        /// <returns>Обновлённый клиент.</returns>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ClientDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateClientDto dto)
        {
            var client = await _clientService.UpdateAsync(id, dto);

            if (client == null)
                return NotFound();

            return Ok(client);
        }
        /// <summary>
        /// Удаляет клиента по его идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор клиента.</param>
        /// <returns>Результат удаления клиента.</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _clientService.DeleteAsync(id);

            return result switch
            {
                ClientDeleteResult.Deleted => NoContent(),
                ClientDeleteResult.NotFound => NotFound(),
                ClientDeleteResult.HasOrders => Conflict(new
                {
                    message = "Нельзя удалить клиента, у которого есть заказы."
                }),
                _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }
    }
}
