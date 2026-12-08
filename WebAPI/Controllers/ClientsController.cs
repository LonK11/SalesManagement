using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.DTOs.Clients;
using WebAPI.Services;

namespace WebAPI.Controllers
{
    /// <summary>
    /// Обработка сущности Client
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,Cashier")]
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
            var clients = await _clientService.GetAllAsync();

            return Ok(clients);
        }

        /// <summary>
        /// Получает клиента по его идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор клиента.</param>
        /// <returns>Клиент или статус 404, если он не найден.</returns>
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
        /// <returns>Созданный клиент.</returns>
        [HttpPost]
        [ProducesResponseType(typeof(ClientDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] CreateClientDto dto)
        {
            var result = await _clientService.CreateAsync(dto);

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
            var result = await _clientService.UpdateAsync(id, dto);

            return result.Status switch
            {
                ServiceStatus.Success => Ok(result.Data),

                ServiceStatus.NotFound => NotFound(new { message = result.Error }),

                ServiceStatus.Conflict => Conflict(new { message = result.Error }),

                _ => BadRequest(new { message = result.Error })
            };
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