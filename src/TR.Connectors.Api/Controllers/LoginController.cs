using Microsoft.AspNetCore.Mvc;
using TR.Connectors.Api.Auth;
using TR.Connectors.Api.Contexts;
using TR.Connectors.Api.Helpers;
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
        private UserContext _userContext;

        public LoginController(IConfiguration configuration, UserContext userContext)
        {
            _configuration = configuration;
            _userContext = userContext;
        }

        /// <summary>
        /// Auth
        /// </summary>
        /// <param name="request">LoginRequest</param>
        /// <returns>TokenResponse</returns>
        [HttpPost("login")]
        public async Task<TokenResponse> LoginAsync(LoginRequest request)
        {
            var user = _userContext.Users.FirstOrDefault(x => x.Login == request.login);

            if (user == null)
            {
                return new TokenResponse
                {
                    success = false,
                    errorText = "No user.."
                };
            }

            if (user.Status == "Lock")
            {
                return new TokenResponse
                {
                    success = false,
                    errorText = "User is locked.."
                };
            }

            if (request.login == user.Login && PassHelper.GetHash(request.password) == user.HashPassword)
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