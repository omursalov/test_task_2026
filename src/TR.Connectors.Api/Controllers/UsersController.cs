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

            _userContext.Properties.Add(new UserProperty("firstName", request.firstName, user.Login));
            _userContext.Properties.Add(new UserProperty("status", request.status, user.Login));
            _userContext.Properties.Add(new UserProperty("telephoneNumber", request.telephoneNumber, user.Login));
            _userContext.Properties.Add(new UserProperty("isLead", ParseHelper.BoolToString(request.isLead), user.Login));
            _userContext.Properties.Add(new UserProperty("lastName", request.lastName, user.Login));
            _userContext.Properties.Add(new UserProperty("middleName", request.middleName, user.Login));
            _userContext.Properties.Add(new UserProperty("login", request.login, user.Login));

            await _userContext.Users.AddAsync(user);
            await _userContext.SaveChangesAsync();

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
                var prop = _userContext.Properties.FirstOrDefaultAsync();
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
                data = new UserPropertyData
                {
                    firstName = user.Properties.FirstOrDefault(x => x.Name == "firstName")?.Value,
                    isLead = ParseHelper.StringToBool(user.Properties.FirstOrDefault(x => x.Name == "isLead")?.Value),
                    lastName = user.Properties.FirstOrDefault(x => x.Name == "lastName")?.Value,
                    middleName = user.Properties.FirstOrDefault(x => x.Name == "middleName")?.Value,
                    login = user.Properties.FirstOrDefault(x => x.Name == "login")?.Value,
                    status = user.Properties.FirstOrDefault(x => x.Name == "status")?.Value,
                    telephoneNumber = user.Properties.FirstOrDefault(x => x.Name == "telephoneNumber")?.Value,
                }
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