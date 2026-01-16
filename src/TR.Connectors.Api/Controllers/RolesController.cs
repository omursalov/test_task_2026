using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TR.Connectors.Api.Contexts;
using TR.Connectors.Api.Responses;

namespace WebApplication1.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/v1/roles")]
    public class RolesController : ControllerBase
    {
        private RoleContext _roleContext;

        public RolesController(RoleContext roleContext)
        {
            _roleContext = roleContext;
        }

        /// <summary>
        /// Get all
        /// </summary>
        /// <returns>RoleResponse</returns>
        [HttpGet("all")]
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
    }
}