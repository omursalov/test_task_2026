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
    [Route("api/v1")]
    public class RightsController : ControllerBase
    {
        private UserContext _userContext;

        public RightsController(UserContext userContext)
        {
            _userContext = userContext;
        }

        /// <summary>
        /// Add right
        /// </summary>
        /// <param name="userLogin">userLogin</param>
        /// <param name="rightName">rightName</param>
        /// <returns>HttpStatusCode 200 OK if success</returns>
        [HttpPut("~/api/v1/users/{userLogin?}/add/rights/{rightName?}")]
        public async Task<HttpStatusCode> AddRightAsync(string? userLogin, string? rightName)
        {
            if (!(await _userContext.Rights.AnyAsync(x => x.Name == rightName && x.Login == userLogin)))
            {
                await _userContext.Rights.AddAsync(new Right(rightName, userLogin));
                await _userContext.SaveChangesAsync();
            }

            return HttpStatusCode.OK;
        }

        /// <summary>
        /// Get all rights
        /// </summary>
        /// <returns>RightResponse</returns>
        [HttpGet("~/api/v1/rights/all")]
        public async Task<RightResponse> AllAsync()
        {
            var roles = await _userContext.Rights.ToListAsync();
            return new RightResponse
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
        /// Drop right
        /// </summary>
        /// <param name="userLogin">userLogin</param>
        /// <param name="rightName">rightName</param>
        /// <returns>HttpStatusCode 200 OK if success</returns>
        [HttpDelete("~/api/v1/users/{userLogin?}/drop/rights/{rightName?}")]
        public async Task<HttpStatusCode> DropRightAsync(string? userLogin, string? rightName)
        {
            var right = await _userContext.Rights
                .FirstOrDefaultAsync(x => x.Name == rightName && x.Login == userLogin);

            if (right != null)
            {
                _userContext.Rights.Remove(right);
                await _userContext.SaveChangesAsync();
            }

            return HttpStatusCode.OK;
        }

        /// <summary>
        /// Get user rights
        /// </summary>
        /// <returns>RightResponse</returns>
        [HttpGet("~/api/v1/users/{userLogin}/rights")]
        public async Task<RightResponse> GetAllByUserLoginAsync(string? userLogin)
        {
            var rights = await _userContext.Rights.ToListAsync();
            return new RightResponse
            {
                count = rights.Count,
                success = true,
                data = rights.Where(x => userLogin == x.Login).Select(x => new RoleRightResponseItem
                {
                    id = x.Id,
                    name = x.Name
                }).ToList()
            };
        }
    }
}