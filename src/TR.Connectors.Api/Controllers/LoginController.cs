using Microsoft.AspNetCore.Mvc;
using TR.Connectors.Api.Auth;
using TR.Connectors.Api.Requests;
using TR.Connectors.Api.Responses;

namespace WebApplication1.Controllers
{
    /// <summary>
    /// Use it for get access token (bearer)
    /// </summary>
    [ApiController]
    [Route("api/v1")]
    public class LoginController : ControllerBase
    {
        private IConfiguration _configuration;

        public LoginController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        /// <summary>
        /// Auth
        /// </summary>
        /// <param name="request">LoginRequest</param>
        /// <returns>TokenResponse</returns>
        [HttpPost("login")]
        public async Task<TokenResponse> LoginAsync(LoginRequest request)
        {
            var login = _configuration["Authentication:Login"];
            var pass = _configuration["Authentication:Pass"];

            if (request.login == login && request.password == pass)
            {
                return new TokenResponse
                {
                    success = true,
                    count = 1,
                    data = new TokenResponseData
                    {
                        access_token = JwtSecurity.CreateToken(_configuration, request.login)
                    }
                };
            }
            else
            {
                return new TokenResponse
                {
                    success = false,
                    errorText = "No auth.."
                };
            }
        }
    }
}