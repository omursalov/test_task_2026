using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using TR.Connectors.Api.Contexts;
using TR.Connectors.Api.Entities;
using TR.Connectors.Api.Requests;
using TR.Connectors.Api.Responses;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TR.Connectors.Api.Controllers
{
    //[Authorize]
    [ApiController]
    [Route("api/v1/users")]
    public class UsersController : ControllerBase
    {
        private UserContext _userContext;

        public UsersController(UserContext userContext)
        {
            _userContext = userContext;
        }

        /// <summary>
        /// Создать user
        /// </summary>
        /// <param name="request">CreateUSerDTO</param>
        /// <returns>Task</returns>
        [HttpPost("create")]
        public async Task<HttpStatusCode> Create(CreateUserRequest request)
        {
            using (var mySHA256 = SHA256.Create())
            {
                var bytes = mySHA256.ComputeHash(Encoding.UTF8.GetBytes(request.password));
                var hashPassword = Encoding.UTF8.GetString(bytes);
                await _userContext.Users.AddAsync(new User(request.login, hashPassword));
                _userContext.SaveChanges();
                return HttpStatusCode.OK;
            }
        }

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
