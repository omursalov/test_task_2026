using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using TR.Connectors.Api.Contexts;
using TR.Connectors.Api.Entities;
using TR.Connectors.Api.Requests;
using TR.Connectors.Api.Responses;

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

        /// <summary>
        /// Create user
        /// </summary>
        /// <param name="request">CreateUserRequest</param>
        /// <returns>HttpStatusCode 200 OK if success</returns>
        [HttpPost("create")]
        public async Task<HttpStatusCode> Create(CreateUserRequest request)
        {
            if (!(await _userContext.Users.AnyAsync(x => x.Login == request.login)))
            {
                return HttpStatusCode.OK;
            }

            using (var mySHA256 = SHA256.Create())
            {
                var bytes = mySHA256.ComputeHash(Encoding.UTF8.GetBytes(request.password));
                var hashPassword = Encoding.UTF8.GetString(bytes);
                await _userContext.Users.AddAsync(new User(request.login, hashPassword));
                await _userContext.SaveChangesAsync();
                return HttpStatusCode.OK;
            }
        }

        /// <summary>
        /// Get all properties of user
        /// </summary>
        /// <param name="userLogin">userLogin</param>
        /// <returns>UserPropertyResponse</returns>
        [HttpGet("~/api/v1/users/{userLogin?}")]
        public async Task<UserPropertyResponse> GetPropertiesAsync(string? userLogin)
        {
            var user = await _userContext.Users
                .Where(x => x.Login == userLogin)
                .FirstOrDefaultAsync();
            
            if (user == null)
            {
                return new UserPropertyResponse
                {
                    success = true,
                    data = new UserPropertyData
                    {
                    }
                };
            }

            return new UserPropertyResponse
            {
                success = true,
                data = new UserPropertyData
                {
                    status = user.Status
                }
            };
        }

        /// <summary>
        /// Get all
        /// </summary>
        /// <returns>UserResponse</returns>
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