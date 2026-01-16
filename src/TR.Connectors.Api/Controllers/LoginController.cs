using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TR.Connectors.Api.Auth;
using TR.Connectors.Api.Requests;
using TR.Connectors.Api.Responses;

namespace WebApplication1.Controllers
{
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
        /// Авторизация
        /// </summary>
        /// <param name="request">LoginRequest</param>
        /// <returns>TokenResponse</returns>
        [HttpPost("login")]
        public async Task<TokenResponse> LoginAsync(LoginRequest request)
        {
            var token = JwtSecurity.CreateToken(_configuration, request.login);

            return new TokenResponse
            {
                data = new TokenResponseData
                {
                    access_token = token
                }
            };
        }
    }
}