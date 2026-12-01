using Microsoft.AspNetCore.Mvc;
using Shared.DTOs.Auth;
using WebAPI.Services;

namespace WebAPI.Controllers
{

    /// <summary>
    /// Контроллер авторизации пользователей.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : Controller
    {
        private readonly AuthService _authService;
        public AuthController(AuthService authService)
        {
            _authService = authService;
        }
        /// <summary>
        /// Авторизация кассира и получение JWT-токена.
        /// </summary>
        /// <param name="dto">Данные для входа.</param>
        /// <returns>Данные пользователя и JWT-токен.</returns>
        [HttpPost("login")]
        [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var result = await _authService.AuthenticateAsync(
                dto.Login, 
                dto.Password);

            if(result == null)
            {
                return Unauthorized(new
                {
                    Message = "Неверный логин или пароль."
                });
            }

            return Ok(result);
        }   
    }
}
