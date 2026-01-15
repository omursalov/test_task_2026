using Microsoft.AspNetCore.Mvc;
using TR.Connectors.Api.Responses;

namespace TR.Connectors.Api.Controllers
{
    [ApiController]
    [Route("api/v1/users")]
    public class UsersController : ControllerBase
    {
        /// <summary>
        /// Авторизация
        /// </summary>
        /// <param name="request">LoginRequest</param>
        /// <returns>TokenResponse</returns>
        [HttpPost("roles")]
        public async Task<TokenResponse> RolesAsync()
        {
            return null;
        }

        /// <summary>
        /// Авторизация
        /// </summary>
        /// <param name="request">LoginRequest</param>
        /// <returns>TokenResponse</returns>
        [HttpPost("Rights")]
        public async Task<TokenResponse> RightsAsync()
        {
            return null;
        }

        /// <summary>
        /// Авторизация
        /// </summary>
        /// <param name="request">LoginRequest</param>
        /// <returns>TokenResponse</returns>
        [HttpPost("all")]
        public async Task<TokenResponse> AllAsync()
        {
            return null;
        }
    }
}
