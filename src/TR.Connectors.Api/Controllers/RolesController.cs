using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;
using TR.Connectors.Api.Contexts;
using TR.Connectors.Api.Entities;
using TR.Connectors.Api.Responses;

namespace WebApplication1.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/v1/roles")]
    public class RolesController : ControllerBase
    {
        private RoleContext _roleContext;
        private UserContext _userContext;

        public RolesController(RoleContext roleContext, UserContext userContext)
        {
            _roleContext = roleContext;
            _userContext = userContext;
        }

        /// <summary>
        /// Add role to user
        /// </summary>
        /// <param name="userLogin">userLogin</param>
        /// <param name="roleName">roleName</param>
        /// <returns>HttpStatusCode 200 OK if success</returns>
        [HttpPut("~/api/v1/users/{userLogin?}/add/role/{roleName?}")]
        public async Task<HttpStatusCode> AddRoleAsync(string? userLogin, string? roleName)
        {
            await _roleContext.Roles.AddAsync(new Role(roleName, userLogin));
            await _roleContext.SaveChangesAsync();
            return HttpStatusCode.OK;
        }

        /// <summary>
        /// Get all roles
        /// </summary>
        /// <returns>RoleResponse</returns>
        [HttpGet("~/api/v1/users/roles")]
        public async Task<RoleResponse> AllAsync()
        {
            var roles = await _roleContext.Roles.ToListAsync();
            return new RoleResponse
            {
                count = roles.Count,
                success = true,
                data = roles.Select(x => new RoleResponseData
                {
                    id = x.Id,
                    name = x.Name
                }).ToList()
            };
        }

        /// <summary>
        /// Get user roles
        /// </summary>
        /// <returns>RoleResponse</returns>
        [HttpGet("~/api/v1/users/{userLogin}/roles")]
        public async Task<RoleResponse> GetAllByUserLoginAsync(string? userLogin)
        {
            var user = await _userContext.Users.FirstOrDefaultAsync();

            if (user == null)
            {
                return new RoleResponse();
            }

            var roles = await _roleContext.Roles.ToListAsync();

            return new RoleResponse
            {
                count = roles.Count,
                success = true,
                data = roles.Where(x => user.Login == x.Login).Select(x => new RoleResponseData
                {
                    id = x.Id,
                    name = x.Name
                }).ToList()
            };
        }
    }
}