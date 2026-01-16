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
        private UserContext _userContext;

        public RolesController(UserContext userContext)
        {
            _userContext = userContext;
        }

        /// <summary>
        /// Add role
        /// </summary>
        /// <param name="userLogin">userLogin</param>
        /// <param name="roleName">roleName</param>
        /// <returns>HttpStatusCode 200 OK if success</returns>
        [HttpPut("~/api/v1/users/{userLogin?}/add/roles/{roleName?}")]
        public async Task<HttpStatusCode> AddRoleAsync(string? userLogin, string? roleName)
        {
            if (!(await _userContext.Roles.AnyAsync(x => x.Name == roleName && x.Login == userLogin)))
            {
                await _userContext.Roles.AddAsync(new Role(roleName, userLogin));
                await _userContext.SaveChangesAsync();
            }
            
            return HttpStatusCode.OK;
        }

        /// <summary>
        /// Drop role
        /// </summary>
        /// <param name="userLogin">userLogin</param>
        /// <param name="roleName">roleName</param>
        /// <returns>HttpStatusCode 200 OK if success</returns>
        [HttpDelete("~/api/v1/users/{userLogin?}/drop/roles/{roleName?}")]
        public async Task<HttpStatusCode> DropRoleAsync(string? userLogin, string? roleName)
        {
            var role = await _userContext.Roles
                .FirstOrDefaultAsync(x => x.Name == roleName && x.Login == userLogin);

            if (role != null)
            {
                _userContext.Roles.Remove(role);
                await _userContext.SaveChangesAsync();
            }
            
            return HttpStatusCode.OK;
        }

        /// <summary>
        /// Get all roles
        /// </summary>
        /// <returns>RoleResponse</returns>
        [HttpGet("~/api/v1/roles/all")]
        public async Task<RoleResponse> AllAsync()
        {
            var roles = await _userContext.Roles.ToListAsync();
            return new RoleResponse
            {
                count = roles.Count,
                success = true,
                data = roles.Select(x => new RoleRightResponseItem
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
            var roles = await _userContext.Roles.ToListAsync();
            return new RoleResponse
            {
                count = roles.Count,
                success = true,
                data = roles.Where(x => userLogin == x.Login).Select(x => new RoleRightResponseItem
                {
                    id = x.Id,
                    name = x.Name
                }).ToList()
            };
        }
    }
}