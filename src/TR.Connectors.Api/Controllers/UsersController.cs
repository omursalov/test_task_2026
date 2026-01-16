using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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
    [Authorize]
    [ApiController]
    [Route("api/v1/users")]
    public class UsersController : ControllerBase
    {
        private UserContext _userContext;

        public UsersController(UserContext userContext)
        {
            _userContext = userContext;
        }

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

        [HttpPost("roles")]
        public async Task<TokenResponse> RolesAsync()
        {
            return null;
        }

        [HttpPost("Rights")]
        public async Task<TokenResponse> RightsAsync()
        {
            return null;
        }

        [HttpGet("all")]
        public async Task<UserResponse> AllAsync()
        {
            var users = await _userContext.Users.ToListAsync();
            return new UserResponse
            {
                count = users.Count,
                success = true,
                data = users.Select(x => new UserResponseData
                {
                    Id = x.Id,
                    login = x.Login,
                    status = x.Status
                }).ToList()
            };
        }
    }
}
