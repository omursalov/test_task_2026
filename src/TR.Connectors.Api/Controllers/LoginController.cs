using Microsoft.AspNetCore.Mvc;
using TR.Connectors.Api.Requests;
using TR.Connectors.Api.Responses;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/v1")]
    public class LoginController : ControllerBase
    {
        /// <summary>
        /// Авторизация
        /// </summary>
        /// <param name="request">LoginRequest</param>
        /// <returns>TokenResponse</returns>
        [HttpPost("login")]
        public async Task<TokenResponse> LoginAsync(LoginRequest request)
        {
            return new TokenResponse
            {
                data = new TokenResponseData
                {
                    access_token = "sdfsdfdf"
                }
            };
        }
    }
}