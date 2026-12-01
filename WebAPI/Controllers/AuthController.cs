using Microsoft.AspNetCore.Mvc;
using WebAPI.Services;

namespace WebAPI.Controllers
{

    /// <summary>
    /// Контроллер авторизации пользователей.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController
    {
        private readonly AuthService _authService;
        public AuthController(AuthService authService)
        {
            _authService = authService;
        }
    }
}
