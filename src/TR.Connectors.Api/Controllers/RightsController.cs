using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TR.Connectors.Api.Contexts;
using TR.Connectors.Api.Responses;

namespace WebApplication1.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/v1")]
    public class RightsController : ControllerBase
    {
        private RightsContext _rightsContext;

        public RightsController(RightsContext rightsContext)
        {
            _rightsContext = rightsContext;
        }

        /// <summary>
        /// Get all
        /// </summary>
        /// <returns>RightResponse</returns>
        [HttpGet("all")]
        public async Task<RightResponse> AllAsync()
        {
            var rights = await _rightsContext.Rights.ToListAsync();
            return new RightResponse
            {
                count = rights.Count,
                success = true,
                data = rights.Select(x => new RightResponseData
                {
                    id = x.Id,
                    name = x.Name
                }).ToList()
            };
        }
    }
}