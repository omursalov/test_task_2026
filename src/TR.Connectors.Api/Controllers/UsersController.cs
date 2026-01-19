using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Runtime.Intrinsics.Arm;
using System.Security.Cryptography;
using System.Text;
using TR.Connectors.Api.Contexts;
using TR.Connectors.Api.Entities;
using TR.Connectors.Api.Helpers;
using TR.Connectors.Api.Requests;
using TR.Connectors.Api.Responses;

namespace TR.Connectors.Api.Controllers
{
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
        /// Create user.
        /// Without auth. 
        /// </summary>
        /// <param name="request">CreateUserRequest</param>
        /// <returns>HttpStatusCode 200 OK if success</returns>
        [HttpPost("create")]
        public async Task<HttpStatusCode> Create(CreateUserRequest request)
        {
            if (await _userContext.Users.AnyAsync(x => x.Login == request.login))
            {
                return HttpStatusCode.OK;
            }

            var hashPass = PassHelper.GetHash(request.password);

            var user = new User(request.login, hashPass);

            foreach (var prop in UserPropertyHelper.GetProperties(request.login, request))
            {
                _userContext.Properties.Add(prop);
            }

            await _userContext.Users.AddAsync(user);
            await _userContext.SaveChangesAsync();

            return HttpStatusCode.OK;
        }

        /// <summary>
        /// Lock user
        /// </summary>
        /// <param name="request">LockUserRequest</param>
        /// <returns>HttpStatusCode 200 OK if success</returns>
        [HttpPost("lock")]
        public async Task<HttpStatusCode> Lock(LockUserRequest request)
        {
            var user = await _userContext.Users
                .Where(x => x.Login == request.login)
                .FirstOrDefaultAsync();

            if (user != null)
            {
                await _userContext.Users
                    .Where(x => x.Login == user.Login)
                    .ExecuteUpdateAsync(x => x.SetProperty(x => x.Status, "Lock"));
                await _userContext.SaveChangesAsync();
            }

            return HttpStatusCode.OK;
        }

        /// <summary>
        /// Remove user
        /// </summary>
        /// <param name="userLogin">User login</param>
        /// <returns>HttpStatusCode 200 OK if success</returns>
        [HttpDelete("~/api/v1/users/{userLogin?}/remove")]
        public async Task<HttpStatusCode> Remove(string? userLogin)
        {
            var user = await _userContext.Users
                .Where(x => x.Login == userLogin)
                .FirstOrDefaultAsync();

            if (user != null)
            {
                _userContext.Users.Remove(user);
                await _userContext.SaveChangesAsync();
            }

            return HttpStatusCode.OK;
        }

        /// <summary>
        /// Edit user properties
        /// </summary>
        /// <param name="request">EditUserPropertiesRequest</param>
        /// <returns>HttpStatusCode 200 OK if success</returns>
        [HttpPut("edit")]
        public async Task Edit(EditUserPropertiesRequest request)
        {
            if (await _userContext.Users.AnyAsync(x => x.Login == request.login))
            {
                var dict = UserPropertyHelper.GetDict(request);
                var existUserProps = await _userContext.Properties.Where(x => x.UserLogin == request.login).ToListAsync();
                
                foreach (var existUserProp in existUserProps)
                {
                    if (dict.ContainsKey(existUserProp.Name) && dict[existUserProp.Name] != existUserProp.Value)
                    {
                        await _userContext.Properties
                            .Where(x => x.Id == existUserProp.Id)
                            .ExecuteUpdateAsync(x => x.SetProperty(x => x.Value, dict[existUserProp.Name]));
                    }
                }

                await _userContext.SaveChangesAsync();
            }
        }

        /// <summary>
        /// Get all properties of user
        /// </summary>
        /// <param name="userLogin">userLogin</param>
        /// <returns>UserPropertyResponse</returns>
        [Authorize]
        [HttpGet("~/api/v1/users/{userLogin?}")]
        public async Task<UserPropertyResponse> GetPropertiesAsync(string? userLogin)
        {
            var user = await _userContext.Users
                .Where(x => x.Login == userLogin)
                .FirstOrDefaultAsync();

            user.Properties = _userContext.Properties.Where(x => x.UserLogin == userLogin).ToList();

            if (user == null)
            {
                return new UserPropertyResponse
                {
                    success = false,
                    errorText = "Not found..",
                    data = new UserPropertyData
                    {
                    }
                };
            }

            return new UserPropertyResponse
            {
                success = true,
                data = UserPropertyHelper.Get(user.Properties)
            };
        }

        /// <summary>
        /// Get all
        /// </summary>
        /// <returns>UserResponse</returns>
        [Authorize]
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