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
        private RightsContext _rightsContext;
        private UserContext _userContext;

        public RightsController(RightsContext rightsContext, UserContext userContext)
        {
            _rightsContext = rightsContext;
            _userContext = userContext;
        }

        /// <summary>
        /// Add right to user
        /// </summary>
        /// <param name="userLogin">userLogin</param>
        /// <param name="rightName">rightName</param>
        /// <returns>HttpStatusCode 200 OK if success</returns>
        [HttpPut("~/api/v1/users/{userLogin?}/add/right/{rightName?}")]
        public async Task<HttpStatusCode> AddRightAsync(string? userLogin, string? rightName)
        {
            await _rightsContext.Rights.AddAsync(new Right(rightName, userLogin));
            await _rightsContext.SaveChangesAsync();
            return HttpStatusCode.OK;
        }

        /// <summary>
        /// Get all rights
        /// </summary>
        /// <returns>RightResponse</returns>
        [HttpGet("~/api/v1/users/rights")]
        public async Task<RightResponse> AllAsync()
        {
            var roles = await _rightsContext.Rights.ToListAsync();
            return new RightResponse
            {
                count = roles.Count,
                success = true,
                data = roles.Select(x => new RightResponseData
                {
                    id = x.Id,
                    name = x.Name
                }).ToList()
            };
        }

        /// <summary>
        /// Get user rights
        /// </summary>
        /// <returns>RightResponse</returns>
        [HttpGet("~/api/v1/users/{userLogin}/rights")]
        public async Task<RightResponse> GetAllByUserLoginAsync(string? userLogin)
        {
            var user = await _userContext.Users.FirstOrDefaultAsync();

            if (user == null)
            {
                return new RightResponse();
            }

            var rights = await _rightsContext.Rights.ToListAsync();

            return new RightResponse
            {
                count = rights.Count,
                success = true,
                data = rights.Where(x => user.Login == x.Login).Select(x => new RightResponseData
                {
                    id = x.Id,
                    name = x.Name
                }).ToList()
            };
        }
    }
}